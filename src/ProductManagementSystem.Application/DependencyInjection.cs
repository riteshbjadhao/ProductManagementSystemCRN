using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProductManagementSystem.Application.Interfaces;
using ProductManagementSystem.Application.Mapping;
using ProductManagementSystem.Application.Services;
using System.Reflection;

namespace ProductManagementSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        MapsterConfig.RegisterMappings();

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddScoped<IProductService, ProductService>();
        
        return services;
    }
}
