
using Juga.Data.Paging;

namespace Layered.Abstractions.Dtos;

public sealed record GetListBrandListItemDto(long Id, string Name);
public record GetListBrandQueryResponse(GetListResponse<GetListBrandListItemDto> Response);