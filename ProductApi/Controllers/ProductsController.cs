
using Microsoft.AspNetCore.Mvc;
using ProductApi.Models;
using ProductApi.Services;

namespace ProductApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _service;

    public ProductsController(ProductService service)
    {
        _service = service;
    }

    // Demo authentication
    private IActionResult? CheckAuthorization(bool adminOnly = false)
    {
        string? token = Request.Headers.Authorization;

        if (string.IsNullOrWhiteSpace(token))
        {
            return Unauthorized(new ErrorResponse
            {
                StatusCode = 401,
                Message = "Authorization token is required."
            });
        }

        if (token == "Bearer admin-token")
        {
            return null;
        }

        if (token == "Bearer user-token")
        {
            if (adminOnly)
            {
                return StatusCode(403, new ErrorResponse
                {
                    StatusCode = 403,
                    Message = "You do not have permission."
                });
            }

            return null;
        }

        return Unauthorized(new ErrorResponse
        {
            StatusCode = 401,
            Message = "Invalid authorization token."
        });
    }

    // GET: api/products
    // GET: api/products?category=Electronics
    // GET: api/products?minPrice=1000&maxPrice=50000
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] string? category,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice)
    {
        var auth = CheckAuthorization();

        if (auth != null)
        {
            return auth;
        }

        var products = _service.GetAll();

        if (!string.IsNullOrWhiteSpace(category))
        {
            products = products
                .Where(p => p.Category.Equals(
                    category,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (minPrice.HasValue)
        {
            products = products
                .Where(p => p.Price >= minPrice.Value)
                .ToList();
        }

        if (maxPrice.HasValue)
        {
            products = products
                .Where(p => p.Price <= maxPrice.Value)
                .ToList();
        }

        Response.Headers.CacheControl = "no-cache";

        return Ok(products);
    }

    // GET: api/products/1
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var auth = CheckAuthorization();

        if (auth != null)
        {
            return auth;
        }

        var product = _service.GetById(id);

        if (product == null)
        {
            return NotFound(new ErrorResponse
            {
                StatusCode = 404,
                Message = "Product not found."
            });
        }

        return Ok(product);
    }

    // POST: api/products
    [HttpPost]
    public IActionResult Create(ProductRequest request)
    {
        var auth = CheckAuthorization();

        if (auth != null)
        {
            return auth;
        }

        if (_service.SKUExists(request.SKU))
        {
            return Conflict(new ErrorResponse
            {
                StatusCode = 409,
                Message = "SKU already exists."
            });
        }

        var product = _service.Create(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product);
    }

    // PUT: api/products/1
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, ProductRequest request)
    {
        var auth = CheckAuthorization();

        if (auth != null)
        {
            return auth;
        }

        if (_service.GetById(id) == null)
        {
            return NotFound(new ErrorResponse
            {
                StatusCode = 404,
                Message = "Product not found."
            });
        }

        if (_service.SKUExists(request.SKU, id))
        {
            return Conflict(new ErrorResponse
            {
                StatusCode = 409,
                Message = "SKU already exists."
            });
        }

        _service.Update(id, request);

        return Ok(_service.GetById(id));
    }

    // PATCH: api/products/1
    [HttpPatch("{id:int}")]
    public IActionResult Patch(int id, ProductPatchRequest request)
    {
        var auth = CheckAuthorization();

        if (auth != null)
        {
            return auth;
        }

        if (_service.GetById(id) == null)
        {
            return NotFound(new ErrorResponse
            {
                StatusCode = 404,
                Message = "Product not found."
            });
        }

        if (request.Name == null && request.Price == null)
        {
            return BadRequest(new ErrorResponse
            {
                StatusCode = 400,
                Message = "Provide a name or price to update."
            });
        }

        if (request.Name != null &&
            string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new ErrorResponse
            {
                StatusCode = 400,
                Message = "Product name cannot be empty."
            });
        }

        if (request.Price.HasValue && request.Price.Value <= 0)
        {
            return BadRequest(new ErrorResponse
            {
                StatusCode = 400,
                Message = "Price must be greater than zero."
            });
        }

        _service.Patch(id, request.Name, request.Price);

        return Ok(_service.GetById(id));
    }

    // DELETE: api/products/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var auth = CheckAuthorization(adminOnly: true);

        if (auth != null)
        {
            return auth;
        }

        if (!_service.Delete(id))
        {
            return NotFound(new ErrorResponse
            {
                StatusCode = 404,
                Message = "Product not found."
            });
        }

        return NoContent();
    }

    // Testing endpoint for HTTP 500
    [HttpGet("test-error")]
    public IActionResult TestError()
    {
        throw new Exception("Testing server error.");
    }
}
