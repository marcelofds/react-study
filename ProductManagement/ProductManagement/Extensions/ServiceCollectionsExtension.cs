using ProductManagement.Contexts;
using ProductManagement.Repositories;
using ProductManagement.Repositories.Interfaces;
using ProductManagement.Services;
using ProductManagement.Services.Interfaces;

namespace ProductManagement.Extensions;

public static class ServiceCollectionsExtension
{
    public static IServiceCollection AddDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddServices();
        services.(c => new ProdutctManagementContext());
        services.AddRepositories();
        return services;
    }

    private static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
    
    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IProductRepository, ProductRepository>();
        return services;
    }
    
}