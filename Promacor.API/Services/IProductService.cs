using Promacor.API.Models;

namespace Promacor.API.Services;

public interface IProductService
{
    Task<IEnumerable<Product>> GetProductsAsync(string? categoria = null);
    Task<Product?> GetProductByIdAsync(int id);
    Task<IEnumerable<Category>> GetCategoriesAsync();
}
