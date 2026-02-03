using GoTogether.Application.Modules.Catalog.Products.Queries.GetById;
using GoTogether.Application.Modules.Catalog.Products.Queries.List;

namespace GoTogether.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductsController(ISender sender) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<GetProductsByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        var category = await sender.Send(new GetProductsByIdQuery {Id = id}, ct);
        return category;
    }

    [HttpGet]
    public async Task<PageResult<ListProductsQueryDto>> List([FromQuery] ListProductsQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }
}