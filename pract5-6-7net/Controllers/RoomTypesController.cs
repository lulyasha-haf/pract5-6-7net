using Hotel.DAL.Data;
using Hotel.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pract5_6_7net;

namespace pract567net.Controllers;

[ApiController]
[Route("api/room-types")]
public class RoomTypesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<RoomTypeDto>>> GetAll(CancellationToken ct)
    {
        var items = await db.RoomTypes
            .AsNoTracking()
            .OrderBy(rt => rt.Name)
            .Select(rt => new RoomTypeDto(rt.Id, rt.Name, rt.Description))
            .ToListAsync(ct);

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomTypeDto>> GetById(int id, CancellationToken ct)
    {
        var item = await db.RoomTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(rt => rt.Id == id, ct);

        if (item is null)
            return NotFound($"Тип номера з Id={id} не знайдено.");

        return Ok(ToDto(item));
    }

    [HttpGet("{id:int}/rooms")]
    public async Task<ActionResult<List<RoomDto>>> GetRoomsByType(int id, CancellationToken ct)
    {
        var exists = await db.RoomTypes.AsNoTracking().AnyAsync(rt => rt.Id == id, ct);
        if (!exists)
            return NotFound($"Тип номера з Id={id} не знайдено.");

        var rooms = await db.Rooms
            .AsNoTracking()
            .Include(r => r.RoomType)
            .Where(r => r.RoomTypeId == id)
            .OrderBy(r => r.Floor)
            .ThenBy(r => r.Number)
            .Select(r => new RoomDto(
                r.Id,
                r.Number,
                r.Floor,
                r.Capacity,
                r.PricePerNight,
                true,
                r.RoomTypeId,
                r.RoomType != null ? r.RoomType.Name : null))
            .ToListAsync(ct);

        return Ok(rooms);
    }

    [HttpPost]
    public async Task<ActionResult<RoomTypeDto>> Create([FromBody] SaveRoomTypeDto dto, CancellationToken ct)
    {
        var normalizedName = dto.Name.Trim();

        var duplicate = await db.RoomTypes
            .AnyAsync(rt => rt.Name.ToLower() == normalizedName.ToLower(), ct);

        if (duplicate)
            return Conflict($"Тип номера з назвою «{normalizedName}» уже існує.");

        var entity = new RoomType
        {
            Name = normalizedName,
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim()
        };

        db.RoomTypes.Add(entity);
        await db.SaveChangesAsync(ct);

        var result = ToDto(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SaveRoomTypeDto dto, CancellationToken ct)
    {
        var entity = await db.RoomTypes.FirstOrDefaultAsync(rt => rt.Id == id, ct);
        if (entity is null)
            return NotFound($"Тип номера з Id={id} не знайдено.");

        var normalizedName = dto.Name.Trim();

        var duplicate = await db.RoomTypes
            .AnyAsync(rt => rt.Id != id && rt.Name.ToLower() == normalizedName.ToLower(), ct);

        if (duplicate)
            return Conflict($"Тип номера з назвою «{normalizedName}» уже існує.");

        entity.Name = normalizedName;
        entity.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();

        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await db.RoomTypes.FirstOrDefaultAsync(rt => rt.Id == id, ct);
        if (entity is null)
            return NotFound($"Тип номера з Id={id} не знайдено.");

        db.RoomTypes.Remove(entity);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private static RoomTypeDto ToDto(RoomType rt) =>
        new(rt.Id, rt.Name, rt.Description);

    private static RoomDto ToRoomDto(Room r) => new(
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