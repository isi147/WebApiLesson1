using Microsoft.EntityFrameworkCore;
using WebApplication14.Models.Concrestes;

namespace WebApplication14.Context;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
}
