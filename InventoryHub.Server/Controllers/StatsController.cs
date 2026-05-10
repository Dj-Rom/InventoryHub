using Microsoft.AspNetCore.Mvc;
using InventoryHub.Shared;
using InventoryHub.Server.Services;

namespace InventoryHub.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatsController : ControllerBase
{
    private readonly ProductService _productService;

    public StatsController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public IActionResult GetStats()
    {
        var stats = _productService.GetStats();
        return Ok(new ApiResponse<StatsResponse> { Success = true, Data = stats });
    }
}