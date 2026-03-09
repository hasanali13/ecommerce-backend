using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces;

namespace Ecommerce.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IRepository<User> _userRepo;
    private readonly IRepository<Product> _productRepo;
    private readonly IOrderRepository _orderRepo;

    public DashboardService(IRepository<User> userRepo, IRepository<Product> productRepo, IOrderRepository orderRepo)
    {
        _userRepo = userRepo;
        _productRepo = productRepo;
        _orderRepo = orderRepo;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var users = await _userRepo.GetAllAsync();
        var products = await _productRepo.GetAllAsync();
        var orders = await _orderRepo.GetAllOrdersWithDetailsAsync();
        var orderList = orders.ToList();

        return new DashboardDto
        {
            TotalUsers = users.Count(),
            TotalProducts = products.Count(),
            TotalOrders = orderList.Count,
            TotalRevenue = orderList.Sum(o => o.TotalAmount),
            PendingOrders = orderList.Count(o => o.Status == "Pending"),
            RecentOrders = orderList
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .Select(o => new RecentOrderDto
                {
                    Id = o.Id,
                    UserName = o.User?.Name ?? "",
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt
                }).ToList()
        };
    }
}
