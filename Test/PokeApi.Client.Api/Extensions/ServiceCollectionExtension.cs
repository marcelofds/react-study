using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PokeApi.Client.Application.Services;
using PokeApi.Client.Application.Services.Interfaces;
using Test.Configuration;

namespace PokeApi.Client.Application.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection RegisterServices(this IServiceCollection services)
    {
        services.AddScoped<IPokeClientService, PokeClientService>();
        return services;
    }

    public static IServiceCollection RegisterOptions(this IServiceCollection services, IConfiguration configuration)
    {
        var clientOptions = configuration.GetSection(nameof(ClientConfigurationOptions));

        services.Configure<ClientConfigurationOptions>(clientOptions);
        return services;
    }
}