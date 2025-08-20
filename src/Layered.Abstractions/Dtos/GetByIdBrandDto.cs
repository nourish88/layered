
namespace Layered.Abstractions.Dtos;

public sealed record GetByIdBrandDto(long Id,
    string Name,
    DateTime CreatedDate,
    DateTime? UpdatedDate,
    DateTime? DeletedDate);