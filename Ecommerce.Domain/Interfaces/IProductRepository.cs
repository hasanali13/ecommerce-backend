using Ecommerce.Domain.Entities;

namespace Ecommerce.Domain.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<(IEnumerable<Product> Products, int TotalCount)> GetProductsAsync(
        string? search, string? category, decimal? minPrice, decimal? maxPrice,
        string? sortBy, int page, int pageSize);
    Task<Product?> GetProductWithDetailsAsync(int id);
}
