using Hotel.DAL.Data;
using Hotel.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pract5_6_7net;

namespace pract567net.Controllers;

using Hotel.DAL.Data;
using Hotel.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;



[ApiController]
[Route("api/rooms")]
public class RoomsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<RoomDto>>> GetAll(CancellationToken ct)
    {
        var rooms = await db.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .OrderBy(r => r.Floor)
            .ThenBy(r => r.Number)
            .Select(r => ToDto(r))
            .ToListAsync(ct);

        return Ok(rooms);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomDto>> GetById(int id, CancellationToken ct)
    {
        var room = await db.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

        if (room is null)
            return NotFound($"Номер з Id={id} не знайдено.");

        return Ok(ToDto(room));
    }

    [HttpGet("by-number/{number}")]
    public async Task<ActionResult<RoomDto>> GetByNumber(string number, CancellationToken ct)
    {
        var normalized = number.Trim();
        var room = await db.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .FirstOrDefaultAsync(r => r.Number == normalized, ct);

        if (room is null)
            return NotFound($"Номер «{normalized}» не знайдено.");

        return Ok(ToDto(room));
    }

    [HttpPost]
    public async Task<ActionResult<RoomDto>> Create([FromBody] SaveRoomDto dto, CancellationToken ct)
    {
        var roomType = await db.RoomTypes.FirstOrDefaultAsync(rt => rt.Id == dto.RoomTypeId, ct);
        if (roomType is null)
            return NotFound($"Тип номера з Id={dto.RoomTypeId} не знайдено.");

        var normalizedNumber = dto.Number.Trim();
        var exists = await db.Rooms.AnyAsync(r => r.Number == normalizedNumber, ct);
        if (exists)
            return Conflict($"Номер кімнати «{normalizedNumber}» уже зайнятий.");

        var entity = new Room
        {
            RoomTypeId = dto.RoomTypeId,
            Number = normalizedNumber,
            Floor = dto.Floor,
            PricePerNight = dto.PricePerNight,
            Capacity = dto.Capacity
        };

        db.Rooms.Add(entity);
        await db.SaveChangesAsync(ct);
        entity.RoomType = roomType;

        var result = ToDto(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SaveRoomDto dto, CancellationToken ct)
    {
        var entity = await db.Rooms.FirstOrDefaultAsync(r => r.Id == id, ct);
        if (entity is null)
            return NotFound($"Номер з Id={id} не знайдено.");

        var roomTypeExists = await db.RoomTypes.AnyAsync(rt => rt.Id == dto.RoomTypeId, ct);
        if (!roomTypeExists)
            return NotFound($"Тип номера з Id={dto.RoomTypeId} не знайдено.");

        var normalizedNumber = dto.Number.Trim();
        var duplicate = await db.Rooms
            .AnyAsync(r => r.Id != id && r.Number == normalizedNumber, ct);

        if (duplicate)
            return Conflict($"Номер кімнати «{normalizedNumber}» уже зайнятий іншим записом.");

        entity.RoomTypeId = dto.RoomTypeId;
        entity.Number = normalizedNumber;
        entity.Floor = dto.Floor;
        entity.PricePerNight = dto.PricePerNight;
        entity.Capacity = dto.Capacity;

        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await db.Rooms.FirstOrDefaultAsync(r => r.Id == id, ct);
        if (entity is null)
            return NotFound($"Номер з Id={id} не знайдено.");

        db.Rooms.Remove(entity);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private static RoomDto ToDto(Room r) => new(
     r.Id,
     r.Number,
     r.Floor,
     r.Capacity,
     r.PricePerNight,
     true,
     r.RoomTypeId,
     r.RoomType?.Name
 );
}