using Promacor.API.Models;
using Promacor.API.Repositories;

namespace Promacor.API.Services;

public class ProductService(IProductRepository repository) : IProductService
{
    public async Task<IEnumerable<Product>> GetProductsAsync(string? categoria = null)
    {
        if (!string.IsNullOrWhiteSpace(categoria))
            return await repository.GetByCategoryAsync(categoria);
        return await repository.GetAllAsync();
    }

    public Task<Product?> GetProductByIdAsync(int id) =>
        repository.GetByIdAsync(id);

    public Task<IEnumerable<Category>> GetCategoriesAsync() =>
        repository.GetCategoriesAsync();
}
