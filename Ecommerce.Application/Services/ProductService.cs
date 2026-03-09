using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces;

namespace Ecommerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepo;
    private readonly IRepository<Category> _categoryRepo;

    public ProductService(IProductRepository productRepo, IRepository<Category> categoryRepo)
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
    }

    public async Task<ProductListResponseDto> GetProductsAsync(string? search, string? category,
        decimal? minPrice, decimal? maxPrice, string? sortBy, int page, int pageSize)
    {
        var (products, totalCount) = await _productRepo.GetProductsAsync(
            search, category, minPrice, maxPrice, sortBy, page, pageSize);

        return new ProductListResponseDto
        {
            Products = products.Select(MapToDto),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<ProductDto> GetProductByIdAsync(int id)
    {
        var product = await _productRepo.GetProductWithDetailsAsync(id)
            ?? throw new KeyNotFoundException("Product not found.");
        return MapToDto(product);
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
    {
        var category = await _categoryRepo.GetByIdAsync(dto.CategoryId)
            ?? throw new KeyNotFoundException("Category not found.");

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            OriginalPrice = dto.OriginalPrice,
            Stock = dto.Stock,
            CategoryId = dto.CategoryId,
            ImageUrl = dto.ImageUrl,
            Badge = dto.Badge
        };

        await _productRepo.AddAsync(product);
        await _productRepo.SaveChangesAsync();

        product.Category = category;
        return MapToDto(product);
    }

    public async Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto dto)
    {
        var product = await _productRepo.GetProductWithDetailsAsync(id)
            ?? throw new KeyNotFoundException("Product not found.");

        if (dto.Name != null) product.Name = dto.Name;
        if (dto.Description != null) product.Description = dto.Description;
        if (dto.Price.HasValue) product.Price = dto.Price.Value;
        if (dto.OriginalPrice.HasValue) product.OriginalPrice = dto.OriginalPrice.Value;
        if (dto.Stock.HasValue) product.Stock = dto.Stock.Value;
        if (dto.ImageUrl != null) product.ImageUrl = dto.ImageUrl;
        if (dto.Badge != null) product.Badge = dto.Badge;

        if (dto.CategoryId.HasValue)
        {
            var category = await _categoryRepo.GetByIdAsync(dto.CategoryId.Value)
                ?? throw new KeyNotFoundException("Category not found.");
            product.CategoryId = dto.CategoryId.Value;
            product.Category = category;
        }

        await _productRepo.UpdateAsync(product);
        await _productRepo.SaveChangesAsync();

        return MapToDto(product);
    }

    public async Task DeleteProductAsync(int id)
    {
        var product = await _productRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Product not found.");

        await _productRepo.DeleteAsync(product);
        await _productRepo.SaveChangesAsync();
    }

    private static ProductDto MapToDto(Product p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        OriginalPrice = p.OriginalPrice,
        Stock = p.Stock,
        Category = p.Category?.Name ?? "",
        CategoryId = p.CategoryId,
        ImageUrl = p.ImageUrl,
        Badge = p.Badge,
        Rating = p.Rating,
        ReviewCount = p.ReviewCount,
        CreatedAt = p.CreatedAt
    };
}
