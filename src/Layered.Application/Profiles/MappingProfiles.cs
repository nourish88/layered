
using AutoMapper;
using Juga.Data.Paging;
using Layered.Abstractions.Dtos;
using Layered.Domain.Entities;

namespace Layered.Application.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Brand, CreateBrandDto>();

        CreateMap<CreateBrandDto, Brand>();

    }
}