using TestApp.Application.Orders.DTOs;

namespace TestApp.Application.Orders;

public interface IOrderService
{
    Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<List<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<OrderDto> CreateAsync(CreateOrderDto dto, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
