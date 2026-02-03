namespace GoTogether.Application.Modules.Catalog.Products.Queries.GetById;

public class GetProductsByIdQuery : IRequest<GetProductsByIdQueryDto>
{
    public int Id {get; set;}
}