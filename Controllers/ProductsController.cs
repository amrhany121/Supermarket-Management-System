using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupermarketManagementSystem.Data;
using SupermarketManagementSystem.DTOs;
using SupermarketManagementSystem.Models;

namespace SupermarketManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductReadDto>>> GetProducts(string? search, int? categoryId)
        {
            var query = _context.Products.Include(p => p.Category).AsQueryable();

            // لو المستخدم بعت اسم للبحث
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Name.Contains(search) || p.Barcode == search);
            }

            // لو المستخدم عاوز منتجات قسم معين بس
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId);
            }

            var products = await query.Select(p => new ProductReadDto
            {
                Id = p.Id,
                Name = p.Name,
                Barcode = p.Barcode,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CategoryName = p.Category.Name
            }).ToListAsync();

            return Ok(products);
        }
        // 2. إضافة منتج جديد


        [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct(ProductCreateDto productDto)
    {
        // 1. نتأكد إن القسم موجود
        var category = await _context.Categories.FindAsync(productDto.CategoryId);
        if (category == null)
        {
            return BadRequest("القسم ده مش موجود!");
        }

        // 2. نحول الـ DTO لـ Product Model حقيقي عشان يتسيف في الداتابيز
        var product = new Product
        {
            Name = productDto.Name,
            Barcode = productDto.Barcode,
            Price = productDto.Price,
            StockQuantity = productDto.StockQuantity,
            CategoryId = productDto.CategoryId
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return Ok(product);
    }
        // دالة التعديل (Update)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest("الـ ID غير متطابق");
            }

            _context.Entry(product).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(e => e.Id == id))
                {
                    return NotFound("المنتج ده مش موجود في الداتابيز");
                }
                else
                {
                    throw;
                }
            }

            return NoContent(); // 204 Success
        }

        // دالة المسح (Delete) بالمرة عشان لو مش موجودة
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}