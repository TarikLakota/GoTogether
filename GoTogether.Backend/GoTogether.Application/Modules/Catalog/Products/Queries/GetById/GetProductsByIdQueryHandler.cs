namespace GoTogether.Application.Modules.Catalog.Products.Queries.GetById;

public class GetProductsByIdQueryHandler(IAppDbContext context) : IRequestHandler<GetProductsByIdQuery, GetProductsByIdQueryDto>
{
    public async Task<GetProductsByIdQueryDto> Handle(GetProductsByIdQuery request, CancellationToken ct)
    {
        var category = await context.Products.Where(c => c.Id == request.Id).Select(x => new GetProductsByIdQueryDto
        {
            Id = x.Id,
            Name = x.Name,
            IsEnabled = x.IsEnabled,
            Description = x.Description,
            Price = x.Price, 
            StockQuantity = x.StockQuantity,
            CategoryName = x.Category!.Name
        }).FirstOrDefaultAsync(ct);

        if(category == null)
        {
            throw new GoTogetherNotFoundException($"Product category with Id {request.Id} not found.");
        }

        return category;
    }
}