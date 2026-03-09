using Ecommerce.Application.DTOs;

namespace Ecommerce.Application.Interfaces;

public interface IReviewService
{
    Task<ReviewDto> CreateReviewAsync(int userId, CreateReviewDto dto);
    Task<IEnumerable<ReviewDto>> GetProductReviewsAsync(int productId);
}
