using ProductManagement.Domain;

namespace ProductManagement.Services.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductModel>> GetAllProducts();
}