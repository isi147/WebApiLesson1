using WebApplication14.Context;
using WebApplication14.Models.Concrestes;
using WebApplication14.Repositories.Abstracts;

namespace WebApplication14.Repositories.Concretes
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }
    }

}
