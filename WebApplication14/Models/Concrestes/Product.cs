using WebApplication14.Models.Abstracts;

namespace WebApplication14.Models.Concrestes;

public class Product:BaseEntity
{
    public string? Name { get; set; }
    public string? Description { get; set; }

}
