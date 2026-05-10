using Microsoft.AspNetCore.Mvc;
using InventoryHub.Shared;
using InventoryHub.Server.Services;

namespace InventoryHub.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] int page = 1, [FromQuery] int limit = 10)
    {
        var products = _productService.GetAll();
        var totalItems = products.Count();
        var totalPages = (int)Math.Ceiling(totalItems / (double)limit);
        var paginated = products.Skip((page - 1) * limit).Take(limit).ToList();

        var response = new ApiResponse<IEnumerable<Product>>
        {
            Success = true,
            Data = paginated,
            Pagination = new PaginationMeta
            {
                CurrentPage = page,
                TotalPages = totalPages,
                TotalItems = totalItems,
                ItemsPerPage = limit
            },
            Timestamp = DateTime.UtcNow
        };

        Response.Headers.Add("Cache-Control", "private, max-age=60");
        return Ok(response);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = _productService.GetById(id);
        if (product == null)
            return NotFound(new ApiResponse<Product> { Success = false, Error = "Товар не найден" });

        return Ok(new ApiResponse<Product> { Success = true, Data = product });
    }

    [HttpPost]
    public IActionResult Create([FromBody] ProductCreateDto dto)
    {
        var product = _productService.Add(dto);
        return CreatedAtAction(nameof(GetById), new { id = product.Id },
            new ApiResponse<Product> { Success = true, Data = product, Message = "Товар добавлен" });
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] ProductUpdateDto dto)
    {
        var product = _productService.Update(id, dto);
        if (product == null)
            return NotFound(new ApiResponse<Product> { Success = false, Error = "Товар не найден" });

        return Ok(new ApiResponse<Product> { Success = true, Data = product, Message = "Товар обновлен" });
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var deleted = _productService.Delete(id);
        if (!deleted)
            return NotFound(new ApiResponse<bool> { Success = false, Error = "Товар не найден" });

        return Ok(new ApiResponse<bool> { Success = true, Data = true, Message = "Товар удален" });
    }
}