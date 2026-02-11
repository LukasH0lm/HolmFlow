// order-service/Controllers/OrderController.cs
using Microsoft.AspNetCore.Mvc;
using OrderService.Data;
using OrderService.Models;

namespace OrderService.Controllers;

[ApiController]
[Route("[controller]")]
public class OrderController : ControllerBase
{
    private readonly OrderContext _context;

    public OrderController(OrderContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult CreateOrder(Order order)
    {
        // 1. Save to Database (Synchronous for now)
        _context.Orders.Add(order);
        _context.SaveChanges();

        return Ok(order);
    }

    [HttpGet]
    public IActionResult GetOrders()
    {
        return Ok(_context.Orders.ToList());
    }
}
