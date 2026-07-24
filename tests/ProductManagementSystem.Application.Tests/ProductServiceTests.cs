using FluentAssertions;
using Moq;
using ProductManagementSystem.Application.Interfaces;
using ProductManagementSystem.Application.Mapping;
using ProductManagementSystem.Application.Services;
using ProductManagementSystem.Domain.Entities;

namespace ProductManagementSystem.Application.Tests;

public class ProductServiceTests
{
    private readonly Mock<IGenericRepository<Product>> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly ProductService _sut; // System Under Test

    public ProductServiceTests()
    {
        _repositoryMock = new Mock<IGenericRepository<Product>>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _sut = new ProductService(_repositoryMock.Object, _unitOfWorkMock.Object);

        MapsterConfig.RegisterMappings(); // Initialize mapping for tests
    }

    [Fact]
    public async Task GetAllProductsAsync_ShouldReturnAllProducts()
    {
        // Arrange
        var products = new List<Product>
        {
            new Product { Id = 1, ProductName = "Product 1" },
            new Product { Id = 2, ProductName = "Product 2" }
        };
        _repositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(products);

        // Act
        var result = await _sut.GetAllProductsAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.First().ProductName.Should().Be("Product 1");
    }

    [Fact]
    public async Task GetProductByIdAsync_ExistingId_ShouldReturnProduct()
    {
        // Arrange
        var product = new Product { Id = 1, ProductName = "Product 1" };
        _repositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(product);

        // Act
        var result = await _sut.GetProductByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.ProductName.Should().Be("Product 1");
    }

    [Fact]
    public async Task GetProductByIdAsync_NonExistingId_ShouldReturnNull()
    {
        // Arrange
        _repositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Product?)null);

        // Act
        var result = await _sut.GetProductByIdAsync(99);

        // Assert
        result.Should().BeNull();
    }
}
