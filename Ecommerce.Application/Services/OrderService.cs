using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces;

namespace Ecommerce.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepo;
    private readonly ICartRepository _cartRepo;

    public OrderService(IOrderRepository orderRepo, ICartRepository cartRepo)
    {
        _orderRepo = orderRepo;
        _cartRepo = cartRepo;
    }

    public async Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto dto)
    {
        var cart = await _cartRepo.GetCartByUserIdAsync(userId)
            ?? throw new InvalidOperationException("Cart is empty.");

        if (!cart.Items.Any())
            throw new InvalidOperationException("Cart is empty.");

        var order = new Order
        {
            UserId = userId,
            ShippingName = dto.ShippingName,
            ShippingEmail = dto.ShippingEmail,
            ShippingAddress = dto.ShippingAddress,
            ShippingCity = dto.ShippingCity,
            ShippingZip = dto.ShippingZip,
            Status = "Pending",
            Items = cart.Items.Select(ci => new OrderItem
            {
                ProductId = ci.ProductId,
                Quantity = ci.Quantity,
                Price = ci.Product?.Price ?? 0
            }).ToList(),
            TotalAmount = cart.Items.Sum(ci => (ci.Product?.Price ?? 0) * ci.Quantity)
        };

        await _orderRepo.AddAsync(order);

        // Clear the cart
        cart.Items.Clear();
        await _orderRepo.SaveChangesAsync();

        var savedOrder = await _orderRepo.GetOrderWithDetailsAsync(order.Id);
        return MapToDto(savedOrder!);
    }

    public async Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int userId)
    {
        var orders = await _orderRepo.GetOrdersByUserIdAsync(userId);
        return orders.Select(MapToDto);
    }

    public async Task<OrderDto> GetOrderByIdAsync(int id, int userId)
    {
        var order = await _orderRepo.GetOrderWithDetailsAsync(id)
            ?? throw new KeyNotFoundException("Order not found.");

        if (order.UserId != userId)
            throw new UnauthorizedAccessException("You do not have access to this order.");

        return MapToDto(order);
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _orderRepo.GetAllOrdersWithDetailsAsync();
        return orders.Select(MapToDto);
    }

    public async Task<OrderDto> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto dto)
    {
        var order = await _orderRepo.GetOrderWithDetailsAsync(id)
            ?? throw new KeyNotFoundException("Order not found.");

        order.Status = dto.Status;
        await _orderRepo.UpdateAsync(order);
        await _orderRepo.SaveChangesAsync();

        return MapToDto(order);
    }

    private static OrderDto MapToDto(Order o) => new()
    {
        Id = o.Id,
        TotalAmount = o.TotalAmount,
        Status = o.Status,
        ShippingName = o.ShippingName,
        ShippingEmail = o.ShippingEmail,
        ShippingAddress = o.ShippingAddress,
        ShippingCity = o.ShippingCity,
        ShippingZip = o.ShippingZip,
        CreatedAt = o.CreatedAt,
        Items = o.Items.Select(i => new OrderItemDto
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductName = i.Product?.Name ?? "",
            ProductImage = i.Product?.ImageUrl ?? "",
            Quantity = i.Quantity,
            Price = i.Price
        }).ToList()
    };
}
