using Promacor.API.Models;

namespace Promacor.API.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetByCategoryAsync(string categoria);
    Task<IEnumerable<Category>> GetCategoriesAsync();
}
