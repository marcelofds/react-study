using Microsoft.EntityFrameworkCore;
using ProductManagement.Contexts;
using ProductManagement.Domain;
using ProductManagement.Repositories.Interfaces;

namespace ProductManagement.Repositories;

public class ProductRepository : IProductRepository
{
    private ProdutctManagementContext _context;
    public ProductRepository(ProdutctManagementContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductModel>> FindAll()
    {
        return  await  _context.Products.ToListAsync();
    }
}