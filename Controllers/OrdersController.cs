using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagementSystem.Data;
using SupermarketManagementSystem.DTOs;
using SupermarketManagementSystem.Models;

namespace SupermarketManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet("report/daily")]
        public async Task<IActionResult> GetDailyReport()
        {
            var today = DateTime.Today;

            // بنجيب كل الفواتير اللي اتعملت النهاردة
            var sales = await _context.Orders
                .Where(o => o.OrderDate.Date == today)
                .ToListAsync();

            var totalEarnings = sales.Sum(o => o.TotalPrice);
            var ordersCount = sales.Count;

            return Ok(new
            {
                Date = today.ToShortDateString(),
                TotalRevenue = totalEarnings,
                NumberOfOrders = ordersCount,
                Message = totalEarnings > 0 ? "يوم رزق بإذن الله!" : "لسه مبعناش حاجة النهاردة."
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderCreateDto orderDto)
        {
            var order = new Order
            {
                OrderDate = DateTime.Now,
                TotalPrice = 0
            };

            foreach (var item in orderDto.Items)
            {
                // 1. نتأكد إن المنتج موجود
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null) return BadRequest($"المنتج رقم {item.ProductId} مش موجود!");

                // 2. نتأكد إن الكمية تكفي
                if (product.StockQuantity < item.Quantity)
                    return BadRequest($"الكمية لا تكفي للمنتج: {product.Name}");

                // 3. نخصم من المخزن
                product.StockQuantity -= item.Quantity;

                // 4. نحسب السعر ونضيفه لتفاصيل الفاتورة
                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price // بنسيف السعر الحالي
                };

                order.OrderItems.Add(orderItem);
                order.TotalPrice += (product.Price * item.Quantity);
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new { message = "الفاتورة طلعت بنجاح!", total = order.TotalPrice });
        }
    }
}