using Ecommerce.Application.DTOs;

namespace Ecommerce.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync();
}
