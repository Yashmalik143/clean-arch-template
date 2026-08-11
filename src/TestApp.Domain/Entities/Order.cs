using TestApp.Domain.Common;
using TestApp.Domain.Enums;

namespace TestApp.Domain.Entities;

// Sample entity, replace or delete once real domain entities are added
public class Order : BaseAuditableEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
}
