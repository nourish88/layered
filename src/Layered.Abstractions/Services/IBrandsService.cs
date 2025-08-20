
using ErrorOr;
using Juga.Data.Paging;
using Layered.Abstractions.Dtos;
using Layered.Domain.Entities;

namespace Layered.Abstractions.Services;

public interface IBrandsService
{
    public Task<ErrorOr<Brand>> CreateBrandAsync(CreateBrandDto createBrandDto, CancellationToken token);
    public Task<ErrorOr<GetListResponse<GetListBrandListItemDto>>> GetListBrandQueryAsync(PageRequest pageRequest, CancellationToken token);
    public Task<ErrorOr<GetByIdBrandDto>> GetByIdQueryAsync(long id, CancellationToken token);

}