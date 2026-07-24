using ProductManagementSystem.Application.DTOs;

namespace ProductManagementSystem.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<ProductDto> CreateProductAsync(ProductCreateDto createDto);
    Task<bool> UpdateProductAsync(int id, ProductUpdateDto updateDto);
    Task<bool> DeleteProductAsync(int id);
}
