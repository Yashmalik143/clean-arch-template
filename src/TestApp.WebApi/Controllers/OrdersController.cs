using Microsoft.AspNetCore.Mvc;
using TestApp.Application.Orders;
using TestApp.Application.Orders.DTOs;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;

namespace TestApp.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService) => _orderService = orderService;

    [HttpGet]
    public async Task<ActionResult<List<OrderDto>>> Get(CancellationToken cancellationToken) =>
        await _orderService.GetAllAsync(cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var order = await _orderService.GetByIdAsync(id, cancellationToken);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Post(CreateOrderDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var order = await _orderService.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }
        catch (ValidationException ex)
        {
            return ValidationProblem(string.Join("; ", ex.Errors.Select(e => e.ErrorMessage)));
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        await _orderService.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
