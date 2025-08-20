
using Juga.Api.Bases;
using Juga.Data.Paging;
using Layered.Abstractions.Dtos;
using Microsoft.AspNetCore.Mvc;

using Layered.Abstractions.Services;


namespace Layered.Api.Controllers;

public class BrandsController(IBrandsService service) : BaseCleanArcApiController
{
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CreateBrandDto createBrandDto, CancellationToken token)
    {
        var result =await service.CreateBrandAsync(createBrandDto!,token);
        return result.Match(brand => CreatedAtAction(actionName: nameof(GetById), routeValues: new { Id = brand.Id }, value: brand), 
            error => Problem(error.ToString()));
    }
    [HttpGet]

    public async Task<IActionResult> GetList([FromQuery] PageRequest pageRequest, CancellationToken token)
    {
        var result = await service?.GetListBrandQueryAsync(pageRequest, token)!;
        return Ok(result);
    }
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById([FromRoute] long id, CancellationToken token)
    {
       
        var  result = await service?.GetByIdQueryAsync(id, token)!;

        return Ok(result);
    }
}