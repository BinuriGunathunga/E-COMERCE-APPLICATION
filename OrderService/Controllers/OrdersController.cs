using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Models;
using System.Text.Json;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly OrderServiceContext _context;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public OrdersController(OrderServiceContext context, HttpClient httpClient, IConfiguration configuration)
        {
            _context = context;
            _httpClient = httpClient;
            _configuration = configuration;
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            var orders = await _context.Orders.ToListAsync();

            // Enrich orders with user and product information
            foreach (var order in orders)
            {
                try
                {
                    // Get user information
                    var userResponse = await _httpClient.GetAsync($"http://localhost:5001/api/users/{order.UserId}");
                    if (userResponse.IsSuccessStatusCode)
                    {
                        var userJson = await userResponse.Content.ReadAsStringAsync();
                        var userInfo = JsonSerializer.Deserialize<JsonElement>(userJson);
                        order.UserName = userInfo.GetProperty("name").GetString();
                    }

                    // Get product information
                    var productResponse = await _httpClient.GetAsync($"http://localhost:5002/api/products/{order.ProductId}");
                    if (productResponse.IsSuccessStatusCode)
                    {
                        var productJson = await productResponse.Content.ReadAsStringAsync();
                        var productInfo = JsonSerializer.Deserialize<JsonElement>(productJson);
                        order.ProductName = productInfo.GetProperty("name").GetString();
                    }
                }
                catch (Exception ex)
                {
                    // Log error but continue processing
                    Console.WriteLine($"Error enriching order {order.Id}: {ex.Message}");
                }
            }

            return orders;
        }

        // GET: api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            // Enrich with user and product information
            try
            {
                var userResponse = await _httpClient.GetAsync($"http://localhost:5001/api/users/{order.UserId}");
                if (userResponse.IsSuccessStatusCode)
                {
                    var userJson = await userResponse.Content.ReadAsStringAsync();
                    var userInfo = JsonSerializer.Deserialize<JsonElement>(userJson);
                    order.UserName = userInfo.GetProperty("name").GetString();
                }

                var productResponse = await _httpClient.GetAsync($"http://localhost:5002/api/products/{order.ProductId}");
                if (productResponse.IsSuccessStatusCode)
                {
                    var productJson = await productResponse.Content.ReadAsStringAsync();
                    var productInfo = JsonSerializer.Deserialize<JsonElement>(productJson);
                    order.ProductName = productInfo.GetProperty("name").GetString();
                    order.UnitPrice = productInfo.GetProperty("price").GetDouble();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enriching order {order.Id}: {ex.Message}");
            }

            return order;
        }

        // POST: api/Orders
        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(OrderCreateDto orderDto)
        {
            try
            {
                // Validate user exists
                var userResponse = await _httpClient.GetAsync($"http://localhost:5001/api/users/{orderDto.UserId}");
                if (!userResponse.IsSuccessStatusCode)
                {
                    return BadRequest("User not found");
                }

                // Validate product exists and get price
                var productResponse = await _httpClient.GetAsync($"http://localhost:5002/api/products/{orderDto.ProductId}");
                if (!productResponse.IsSuccessStatusCode)
                {
                    return BadRequest("Product not found");
                }

                var productJson = await productResponse.Content.ReadAsStringAsync();
                var productInfo = JsonSerializer.Deserialize<JsonElement>(productJson);
                var productPrice = productInfo.GetProperty("price").GetDouble();
                var inventory = productInfo.GetProperty("inventory").GetInt32();

                // Check inventory
                if (inventory < orderDto.Quantity)
                {
                    return BadRequest("Insufficient inventory");
                }

                // Create order
                var order = new Order
                {
                    UserId = orderDto.UserId,
                    ProductId = orderDto.ProductId,
                    Quantity = orderDto.Quantity,
                    UnitPrice = productPrice,
                    OrderDate = DateTime.UtcNow
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating order: {ex.Message}");
            }
        }

        // PUT: api/Orders/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrder(int id, Order order)
        {
            if (id != order.Id)
            {
                return BadRequest();
            }

            _context.Entry(order).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Orders/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }
    }
}