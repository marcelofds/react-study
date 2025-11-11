using ProductManagement.Contexts;
using ProductManagement.Domain;
using ProductManagement.Repositories.Interfaces;
using ProductManagement.Services.Interfaces;

namespace ProductManagement.Services;

public class ProductService : IProductService
{
    private IProductRepository _repository;
    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }
    public async Task<IEnumerable<ProductModel>> GetAllProducts()
    {
        return await _repository.FindAll();
    }
}