using FluentAssertions;
using System.Net;
using System.Net.Http.Headers;

namespace ProductManagementSystem.API.Tests;

public class ProductsControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProductsControllerIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
        
        // Setup authentication here if needed.
        // e.g., generate a dummy JWT token or bypass Auth in test configuration.
        // For this skeleton, we'll assume a 401 Unauthorized is a successful response 
        // to prove the endpoint exists and requires auth.
    }

    [Fact]
    public async Task GetAll_ShouldReturnUnauthorized_WhenNoTokenProvided()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/products");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
