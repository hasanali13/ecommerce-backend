using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces;

namespace Ecommerce.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepo;
    private readonly IProductRepository _productRepo;

    public ReviewService(IReviewRepository reviewRepo, IProductRepository productRepo)
    {
        _reviewRepo = reviewRepo;
        _productRepo = productRepo;
    }

    public async Task<ReviewDto> CreateReviewAsync(int userId, CreateReviewDto dto)
    {
        var product = await _productRepo.GetByIdAsync(dto.ProductId)
            ?? throw new KeyNotFoundException("Product not found.");

        var existing = await _reviewRepo.FindAsync(r => r.UserId == userId && r.ProductId == dto.ProductId);
        if (existing.Any())
            throw new InvalidOperationException("You have already reviewed this product.");

        var review = new Review
        {
            UserId = userId,
            ProductId = dto.ProductId,
            Rating = dto.Rating,
            Comment = dto.Comment
        };

        await _reviewRepo.AddAsync(review);

        // Update product rating
        var reviews = (await _reviewRepo.GetReviewsByProductIdAsync(dto.ProductId)).ToList();
        reviews.Add(review);
        product.Rating = reviews.Average(r => r.Rating);
        product.ReviewCount = reviews.Count;
        await _productRepo.UpdateAsync(product);

        await _reviewRepo.SaveChangesAsync();

        return new ReviewDto
        {
            Id = review.Id,
            ProductId = review.ProductId,
            UserName = "", // Will be set after re-fetching
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt
        };
    }

    public async Task<IEnumerable<ReviewDto>> GetProductReviewsAsync(int productId)
    {
        var reviews = await _reviewRepo.GetReviewsByProductIdAsync(productId);
        return reviews.Select(r => new ReviewDto
        {
            Id = r.Id,
            ProductId = r.ProductId,
            UserName = r.User?.Name ?? "",
            Rating = r.Rating,
            Comment = r.Comment,
            CreatedAt = r.CreatedAt
        });
    }
}
