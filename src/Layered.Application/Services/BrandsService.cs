
using AutoMapper;
using ErrorOr;
using Juga.Data.Abstractions;
using Juga.Data.Paging;
using Layered.Abstractions.Dtos;
using Layered.Abstractions.Services;
using Layered.Domain.Entities;

namespace Layered.Application.Services;

public class BrandsService(IRepository<Brand> repo, IMapper mapper):IBrandsService
{
    public async Task<ErrorOr<Brand>> CreateBrandAsync(CreateBrandDto createBrandDto,CancellationToken token)
    {
        
        var brand= mapper.Map<Brand>(createBrandDto);
        await repo.InsertAsync(brand, token);
        await repo.SaveChangesAsync();
        return brand;
    }

    public Task<ErrorOr<GetListResponse<GetListBrandListItemDto>>> GetListBrandQueryAsync(PageRequest pageRequest, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<ErrorOr<GetByIdBrandDto>> GetByIdQueryAsync(long id, CancellationToken token)
    {
        throw new NotImplementedException();
    }
}