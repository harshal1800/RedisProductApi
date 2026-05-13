using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RedisProductApi.Data;
using RedisProductApi.Models;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace RedisProductApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IDistributedCache _cache;

        public ProductsController(
    AppDbContext context,
    IDistributedCache cache)
        {
            _context = context;

            _cache = cache;
        }

        // GET: api/products
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            string cacheKey = "products";

            // Try getting data from Redis cache
            var cachedData = await _cache.GetStringAsync(cacheKey);

            if (!string.IsNullOrEmpty(cachedData))
            {
                Console.WriteLine("CACHE HIT");

                var cachedProducts =
                    JsonSerializer.Deserialize<List<Product>>(cachedData);

                return Ok(cachedProducts);
            }

            Console.WriteLine("CACHE MISS");

            // Fetch data from SQL Server
            var products = await _context.Products.ToListAsync();

            // Convert product list into JSON
            var jsonData = JsonSerializer.Serialize(products);

            // Cache expiration settings
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2)
            };

            // Save data into Redis
            await _cache.SetStringAsync(
                cacheKey,
                jsonData,
                options);

            return Ok(products);
        }

        // GET: api/products/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<IActionResult> CreateProduct(Product product)
        {
            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            // Remove old cache
            await _cache.RemoveAsync("products");

            return Ok(product);
        }

        // PUT: api/products/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, Product updatedProduct)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.Stock = updatedProduct.Stock;

            await _context.SaveChangesAsync();
            await _cache.RemoveAsync("products");

            return Ok(product);
        }

        // DELETE: api/products/1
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
            await _cache.RemoveAsync("products");

            return Ok("Product deleted successfully");
        }
    }
}