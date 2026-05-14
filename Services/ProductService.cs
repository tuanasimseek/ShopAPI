using ShopAPI.Models;

namespace ShopAPI.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 45000, Stock = 10, Category = "Elektronik" },
        new Product { Id = 2, Name = "Mouse", Price = 350, Stock = 50, Category = "Elektronik" },
        new Product { Id = 3, Name = "Klavye", Price = 800, Stock = 30, Category = "Elektronik" },
    };

    public Task<IEnumerable<Product>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<Product>>(_products);
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(product);
    }

    public Task<Product> CreateAsync(Product product)
    {
        product.Id = _products.Max(p => p.Id) + 1;
        _products.Add(product);

        return Task.FromResult(product);
    }

    public Task<bool> UpdateAsync(Product product)
    {
        var existing = _products.FirstOrDefault(p => p.Id == product.Id);

        if (existing is null)
            return Task.FromResult(false);

        existing.Name = product.Name;
        existing.Price = product.Price;
        existing.Stock = product.Stock;
        existing.Category = product.Category;

        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);

        if (product is null)
            return Task.FromResult(false);

        _products.Remove(product);

        return Task.FromResult(true);
    }
}