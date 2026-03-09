using Ecommerce.Application.DTOs;

namespace Ecommerce.Application.Interfaces;

public interface ICartService
{
    Task<CartDto> GetCartAsync(int userId);
    Task<CartDto> AddToCartAsync(int userId, AddToCartDto dto);
    Task<CartDto> RemoveFromCartAsync(int userId, int productId);
}
