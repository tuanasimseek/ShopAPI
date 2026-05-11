using ShopAPI.Models;

namespace ShopAPI.Services;

public interface IProductService
{
    Task<List<Product>>GetAllAsync();
    Task<Product?>GetByIdAsync(int id);
}