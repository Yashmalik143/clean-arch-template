using TestApp.Domain.Enums;

namespace TestApp.Application.Orders.DTOs;

public record OrderDto(int Id, string OrderNumber, string CustomerName, decimal TotalAmount, OrderStatus Status);
