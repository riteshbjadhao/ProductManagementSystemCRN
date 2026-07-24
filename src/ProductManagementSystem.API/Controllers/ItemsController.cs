using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ProductManagementSystem.API.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[Authorize]
public class ItemsController : ControllerBase
{
    // Keeping it simple for the architectural demonstration.
    // In a real application, this would use IItemService similar to IProductService.
    private readonly ILogger<ItemsController> _logger;

    public ItemsController(ILogger<ItemsController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        _logger.LogInformation("Getting all items");
        return Ok(new[] { new { Id = 1, ProductId = 1, Quantity = 10 } });
    }
}
