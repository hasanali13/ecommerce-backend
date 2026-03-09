using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces;

namespace Ecommerce.Application.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepo;
    private readonly IRepository<Product> _productRepo;

    public CartService(ICartRepository cartRepo, IRepository<Product> productRepo)
    {
        _cartRepo = cartRepo;
        _productRepo = productRepo;
    }

    public async Task<CartDto> GetCartAsync(int userId)
    {
        var cart = await _cartRepo.GetCartByUserIdAsync(userId);
        if (cart == null)
            return new CartDto { Items = [], Total = 0 };

        return MapToDto(cart);
    }

    public async Task<CartDto> AddToCartAsync(int userId, AddToCartDto dto)
    {
        var product = await _productRepo.GetByIdAsync(dto.ProductId)
            ?? throw new KeyNotFoundException("Product not found.");

        var cart = await _cartRepo.GetOrCreateCartAsync(userId);

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        if (existingItem != null)
        {
            existingItem.Quantity += dto.Quantity;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                CartId = cart.Id,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            });
        }

        await _cartRepo.SaveChangesAsync();

        var updatedCart = await _cartRepo.GetCartByUserIdAsync(userId);
        return MapToDto(updatedCart!);
    }

    public async Task<CartDto> RemoveFromCartAsync(int userId, int productId)
    {
        var cart = await _cartRepo.GetCartByUserIdAsync(userId)
            ?? throw new KeyNotFoundException("Cart not found.");

        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new KeyNotFoundException("Item not found in cart.");

        cart.Items.Remove(item);
        await _cartRepo.SaveChangesAsync();

        var updatedCart = await _cartRepo.GetCartByUserIdAsync(userId);
        return MapToDto(updatedCart!);
    }

    private static CartDto MapToDto(Cart cart) => new()
    {
        Id = cart.Id,
        Items = cart.Items.Select(i => new CartItemDto
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductName = i.Product?.Name ?? "",
            ProductImage = i.Product?.ImageUrl ?? "",
            Category = i.Product?.Category?.Name ?? "",
            Price = i.Product?.Price ?? 0,
            OriginalPrice = i.Product?.OriginalPrice,
            Quantity = i.Quantity
        }).ToList(),
        Total = cart.Items.Sum(i => (i.Product?.Price ?? 0) * i.Quantity)
    };
}
