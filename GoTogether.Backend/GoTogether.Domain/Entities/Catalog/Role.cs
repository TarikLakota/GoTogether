namespace GoTogether.Domain.Entities.Catalog;

public class Role 
{
    public int Id {get; set;}
    public required string Name { get; set; }
    public required string Description {get; set;}
}