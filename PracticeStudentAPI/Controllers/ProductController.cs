using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PracticeStudentAPI.Data;
using PracticeStudentAPI.Models;

namespace PracticeStudentAPI.Controllers
{
    [Route("api/[controller]")]// => /api/products
    [ApiController] //auto return 400 when validation fails
    public class ProductsController : ControllerBase
    {
        private readonly CatalogDbContext _db;
        public ProductsController (CatalogDbContext db)
        {
            _db = db;
        }
        // GET: /api/products & /api/products?search=abc
        [HttpGet]
        public async Task<ActionResult<List<Product>>> GetAll([FromQuery] string? search)
        {
            var query = _db.Products.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where( p => p.Name.Contains(search));
            }
            return await query.OrderBy(p => p.Id).ToListAsync();
        }
        // GET: /api/products/1
        [HttpGet("id")]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = $"Product {id} not found" });
            }
            return product;
        }
        //POST /api/products
        [HttpPost]
        public async Task<ActionResult<Product>> Create(ProductInput input)
        {
            var product = new Product
            {
                Name = input.Name.Trim(),
                Price = input.Price,
                Stock = input.Stock
            };
            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            //201 created + location header pointing to GetByID
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
        //PUT /api/products/1
        [HttpPut("{id}")]
        public async Task<ActionResult<Product>> Update (int id, ProductInput input)
        {
            var product = await _db.Products.FindAsync(id);
            if(product == null)
            {
                return NotFound(new { messgae = $"Product {id} not found" });
            }
            product.Name = input.Name.Trim();
            product.Price = input.Price;
            product.Stock = input.Stock;

            await _db.SaveChangesAsync();
            return Ok(product);
        }
        //DELETE /api/products/1
        [HttpDelete("id")]
        public async Task<ActionResult<Product>> Delete (int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = $"Product {id} not found" });
            }

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            return NoContent(); //204
        }
    }
}
