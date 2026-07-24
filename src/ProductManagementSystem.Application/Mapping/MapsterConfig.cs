using Mapster;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Mapping;

public class MapsterConfig
{
    public static void RegisterMappings()
    {
        TypeAdapterConfig<Product, ProductDto>.NewConfig();
        TypeAdapterConfig<ProductCreateDto, Product>.NewConfig();
        TypeAdapterConfig<ProductUpdateDto, Product>.NewConfig();

        TypeAdapterConfig<Item, ItemDto>.NewConfig();
        TypeAdapterConfig<ItemCreateDto, Item>.NewConfig();
        TypeAdapterConfig<ItemUpdateDto, Item>.NewConfig();
    }
}
