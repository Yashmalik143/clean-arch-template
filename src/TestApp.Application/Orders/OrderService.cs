using FluentValidation;
using TestApp.Application.Common.Interfaces;
using TestApp.Application.Orders.DTOs;
using TestApp.Domain.Entities;

namespace TestApp.Application.Orders;

public class OrderService : IOrderService
{
    private readonly IRepositoryFactory _repositoryFactory;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateOrderDto> _createValidator;

    public OrderService(IRepositoryFactory repositoryFactory, IUnitOfWork unitOfWork, IValidator<CreateOrderDto> createValidator)
    {
        _repositoryFactory = repositoryFactory;
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
    }

    public async Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await _repositoryFactory.Repository<Order>().GetByIdAsync(id, cancellationToken);
        return order is null ? null : ToDto(order);
    }

    public async Task<List<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _repositoryFactory.Repository<Order>().GetAllAsync(cancellationToken);
        return orders.Select(ToDto).ToList();
    }

    public async Task<OrderDto> CreateAsync(CreateOrderDto dto, CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(dto, cancellationToken);

        return await _unitOfWork.ExecuteAsync(async () =>
        {
            var order = new Order
            {
                OrderNumber = $"ORD-{Guid.NewGuid().ToString()[..8].ToUpperInvariant()}",
                CustomerName = dto.CustomerName,
                TotalAmount = dto.TotalAmount
            };

            await _repositoryFactory.Repository<Order>().AddAsync(order, cancellationToken);

            return ToDto(order);
        }, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteAsync(async () =>
        {
            var repo = _repositoryFactory.Repository<Order>();
            var order = await repo.GetByIdAsync(id, cancellationToken);
            if (order is null)
                return false;

            repo.Remove(order);
            return true;
        }, cancellationToken);
    }

    private static OrderDto ToDto(Order order) =>
        new(order.Id, order.OrderNumber, order.CustomerName, order.TotalAmount, order.Status);
}
