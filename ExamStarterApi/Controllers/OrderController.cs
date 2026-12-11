using ExamStarterApi.Data;
using ExamStarterApi.Domain;
using ExamStarterApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ExamStarterApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController(OrderDbContext _db) : ControllerBase
    {
        // GET: api/<OrderController>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(List<OrderResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<OrderResponse>>> GetAll()
        {
            var orders = await _db.Orders
                .Include(x => x.OrderItems)
                .Select(x => new OrderResponse
                {
                    Id = x.Id,
                    CustomerName = x.CustomerName,
                    CustomerEmail = x.CustomerEmail,
                    OrderDate = x.OrderDate,
                    IsCompleted = x.IsCompleted,
                    Items = x.OrderItems.Select(i => new OrderItemResponse
                    {
                        Id = i.Id,
                        ProductName = i.ProductName,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        Description = i.Description
                    }).ToList()
                }).ToListAsync();
            return Ok(orders);
        }
        

        // GET api/<OrderController>/5
        [HttpGet("{id}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OrderResponse>> GetById(int id)
        {
            var order = await _db.Orders
                .Include(x => x.OrderItems)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(new OrderResponse
            {
                Id = order.Id,
                CustomerName  =order.CustomerName,
                CustomerEmail = order.CustomerEmail,
                OrderDate = order.OrderDate,
                IsCompleted = order.IsCompleted,
                Items = order.OrderItems.Select(i => new OrderItemResponse
                {
                    Id = i.Id,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Description = i.Description
                }).ToList()
            });
        }
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<OrderResponse>> Create(CreateOrderRequest request)
        {
            var order = new Order
            {
                CustomerName = request.CustomerName,
                CustomerEmail = request.CustomerEmail ?? "",
                OrderDate = request.OrderDate,
                IsCompleted = false
            };
            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            return CreatedAtAction
                (nameof(GetById),
                new { Id = order.Id }, order);
        }
        [HttpGet("OrderSummary")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(List<OrderSummary>),(200))]
        public async Task<ActionResult<List<OrderSummary>>> OrderSummary()
        {
            var result = await _db.Orders
                .Include(x => x.OrderItems)
                .Select(x => new OrderSummary
                {
                    OrderId = x.Id,
                    CustomerName = x.CustomerName,
                    ItemCount = x.OrderItems.Count(),
                    TotalPrice = x.OrderItems.Sum(
                        i => i.Quantity * i.UnitPrice)

                }).ToListAsync();

            return Ok(result);
        }

    }
}
