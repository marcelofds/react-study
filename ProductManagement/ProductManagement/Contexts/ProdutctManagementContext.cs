using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.InMemory.Storage.Internal;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Update;
using ProductManagement.Domain;

namespace ProductManagement.Contexts;

public class ProdutctManagementContext : InMemoryDatabase
{
    public DbSet<ProductModel> Products { get; set; }
    
    public ProdutctManagementContext(DatabaseDependencies dependencies, IInMemoryStoreCache storeCache, IDbContextOptions options, IDesignTimeModel designTimeModel, IUpdateAdapterFactory updateAdapterFactory, IDiagnosticsLogger<DbLoggerCategory.Update> updateLogger) : base(dependencies, storeCache, options, designTimeModel, updateAdapterFactory, updateLogger)
    {
    }
}