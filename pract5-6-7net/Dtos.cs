//using System.Runtime.InteropServices;

//// В проектах SDK, таких как этот, некоторые атрибуты сборки, которые ранее определялись
//// в этом файле, теперь автоматически добавляются во время сборки и заполняются значениями,
//// заданными в свойствах проекта. Подробные сведения о том, какие атрибуты включены
//// и как настроить этот процесс, см. на странице: https://aka.ms/assembly-info-properties.


//// При установке значения false для параметра ComVisible типы в этой сборке становятся
//// невидимыми для компонентов COM. Если вам необходимо получить доступ к типу в этой
//// сборке из модели COM, установите значение true для атрибута ComVisible этого типа.

//[assembly: ComVisible(false)]

//// Следующий GUID служит для идентификации библиотеки типов typelib, если этот проект
//// будет видимым для COM.

//[assembly: Guid("6fab630b-89a8-43b5-afe4-23170437a0a7")]
using System.ComponentModel.DataAnnotations;

namespace pract5_6_7net;

public sealed record RoomTypeDto(
    int Id,
    string Name,
    string? Description
);

public sealed record SaveRoomTypeDto
{
    [Required, StringLength(120, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; init; }
}

public sealed record RoomDto(
    int Id,
    string Number,
    int Floor,
    int Capacity,
    decimal PricePerNight,
    bool IsAvailable,
    int RoomTypeId,
    string? RoomTypeName
);

public sealed record SaveRoomDto
{
    [Required, StringLength(20, MinimumLength = 1)]
    public string Number { get; init; } = string.Empty;

    [Range(1, 200)]
    public int Floor { get; init; }

    [Range(1, 20)]
    public int Capacity { get; init; } = 2;

    [Range(0.01, 1000000)]
    public decimal PricePerNight { get; init; }

    public bool IsAvailable { get; init; } = true;

    [Range(1, int.MaxValue)]
    public int RoomTypeId { get; init; }
}