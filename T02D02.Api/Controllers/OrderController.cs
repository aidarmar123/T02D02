// Controllers/OrderController.cs
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using T02D02.Api.Data;    // ← теперь будет найден
using T02D02.Api.Models;

namespace T02D02.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrderController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrderController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Создаёт новый заказ
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(Order order)
    {
        // Устанавливаем дату, если не передана
        if (order.OrderDate == default)
            order.OrderDate = DateTime.UtcNow;

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
    }

    /// <summary>
    /// Обновляет существующий заказ по ID
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrder(int id, Order updatedOrder)
    {
        var existingOrder = await _context.Orders.FindAsync(id);
        if (existingOrder == null)
            return NotFound();

        existingOrder.Description = updatedOrder.Description;
        existingOrder.OrderDate = updatedOrder.OrderDate;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // Вспомогательный метод для CreatedAtAction
    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetOrderById(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
            return NotFound();
        return order;
    }
}