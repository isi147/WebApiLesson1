using WebApplication14.Context;
using WebApplication14.Models.Concrestes;
using WebApplication14.Repositories.Abstracts;

namespace WebApplication14.Repositories.Concretes
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }
    }
}
