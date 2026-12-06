using MiPrimerAPI.DTOs;
using MiPrimerAPI.Models;
using MiPrimerAPI.Repositories;

namespace MiPrimerAPI.Services;

public class ProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo) => _repo = repo;

    public async Task<IEnumerable<ProductDto>> GetAllProducts()
    {
        var products = await _repo.GetAllAsync();
        return products.Select(MapToDto);
    }

    public async Task<ProductDto?> GetProductById(int id)
    {
        var product = await _repo.GetByIdAsync(id);
        return product is null ? null : MapToDto(product);
    }

    public async Task<ProductDto> CreateProduct(CreateProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("El nombre del producto no puede estar vacío.");

        if (dto.Price <= 0)
            throw new ArgumentException("El precio del producto debe ser mayor que cero.");

        var product = new Product
        {
            Name = dto.Name.Trim(),
            Price = dto.Price
        };

        var created = await _repo.AddAsync(product);
        return MapToDto(created);
    }

    public async Task<bool> UpdateProduct(int id, UpdateProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("El nombre del producto no puede estar vacío.");

        if (dto.Price <= 0)
            throw new ArgumentException("El precio del producto debe ser mayor que cero.");

        var product = new Product
        {
            Id = id,
            Name = dto.Name.Trim(),
            Price = dto.Price
        };

        return await _repo.UpdateAsync(product);
    }

    public Task<bool> DeleteProduct(int id) => _repo.DeleteAsync(id);

    private static ProductDto MapToDto(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Price = product.Price
    };
}
