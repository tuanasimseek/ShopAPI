using ShopAPI.Models;

namespace ShopAPI.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop",  Price = 45000, Stock = 10, Category = "Elektronik" },
        new Product { Id = 2, Name = "Mouse",   Price = 350,   Stock = 50, Category = "Elektronik" },
        new Product { Id = 3, Name = "Klavye",  Price = 800,   Stock = 30, Category = "Elektronik" },
    };

    public Task<List<Product>> GetAllAsync()
    {
        return Task.FromResult(_products);
    }

    public Task<Product?>GetByIdAsync(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(product);
    }
}