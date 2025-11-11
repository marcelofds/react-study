using ProductManagement.Domain;

namespace ProductManagement.Repositories.Interfaces;

public interface IProductRepository
{
    Task<IEnumerable<ProductModel>> FindAll();
}