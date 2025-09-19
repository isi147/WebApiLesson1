using WebApplication14.Models.Abstracts;

namespace WebApplication14.Repositories.Abstracts
{
    public interface IGenericRepository<T> where T : BaseEntity, new()
    {
        Task<ICollection<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
        Task SaveChangeAsync();
    }
}
