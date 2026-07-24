using Mapster;
using ProductManagementSystem.Application.DTOs;
using ProductManagementSystem.Application.Interfaces;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Services;

public class ProductService : IProductService
{
    private readonly IGenericRepository<Product> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IGenericRepository<Product> repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        var products = await _repository.GetAllAsync();
        return products.Adapt<IEnumerable<ProductDto>>();
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null) return null;
        
        return product.Adapt<ProductDto>();
    }

    public async Task<ProductDto> CreateProductAsync(ProductCreateDto createDto)
    {
        var product = createDto.Adapt<Product>();
        product.CreatedOn = DateTime.UtcNow;

        await _repository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return product.Adapt<ProductDto>();
    }

    public async Task<bool> UpdateProductAsync(int id, ProductUpdateDto updateDto)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null) return false;

        product.ProductName = updateDto.ProductName;
        product.ModifiedBy = updateDto.ModifiedBy;
        product.ModifiedOn = DateTime.UtcNow;

        _repository.Update(product);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null) return false;

        _repository.Delete(product);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}
