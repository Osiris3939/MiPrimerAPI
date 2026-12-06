using Microsoft.AspNetCore.Mvc;
using MiPrimerAPI.DTOs;
using MiPrimerAPI.Services;

namespace MiPrimerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly ProductService _service;

    public ProductController(ProductService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _service.GetAllProducts();
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetProductById(id);
        if (product is null)
            return NotFound(new { message = $"Producto con ID {id} no encontrado." });

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        try
        {
            var created = await _service.CreateProduct(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        try
        {
            bool updated = await _service.UpdateProduct(id, dto);
            if (!updated)
                return NotFound(new { message = $"Producto con ID {id} no encontrado." });

            return Ok(new { message = $"Producto {id} actualizado correctamente." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _service.DeleteProduct(id);
        if (!deleted)
            return NotFound(new { message = $"Producto con ID {id} no encontrado." });

        return NoContent();
    }
}
