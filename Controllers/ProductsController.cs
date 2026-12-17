using InventoryAndOrderManagementSystem.Data;
using InventoryAndOrderManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace InventoryAndOrderManagementSystem.Controllers
{
    [Route("products")]
    public class ProductsController(MyAppContext myAppContext, IMemoryCache cache) : Controller
    {
        private readonly MyAppContext _context = myAppContext;
        private readonly IMemoryCache _cache = cache;
        private async Task PopulateDropdowns()
        {
            ViewBag.Categories = await _cache.GetOrCreateAsync("DropDown-Categories", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                return await _context.Categories.AsNoTracking().ToListAsync();
            });
            ViewBag.Suppliers = await _cache.GetOrCreateAsync("DropDown-Suppliers", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                return await _context.Suppliers.AsNoTracking().ToListAsync();
            });
        }
        private async Task<bool> SupplierAndCategoryExist(Product product)
        {
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == product.CategoryId);
            var supplierExists = await _context.Suppliers.AnyAsync(s => s.Id == product.SupplierId);

            return categoryExists && supplierExists;
        }
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var products = await _cache.GetOrCreateAsync("Products", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                return await _context.Products
                            .Include(p => p.Category)
                            .Include(p => p.Supplier)
                            .ToListAsync();
            });
            return View(products);
        }
        [HttpGet("details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _cache.GetOrCreateAsync($"Product-{id}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                return await _context.Products.Include(p => p.Category).Include(p => p.Supplier).FirstOrDefaultAsync(s => s.Id == id);
            });
            if (product is null) return NotFound();
            return View(product);
        }
        [HttpGet("create")]
        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View();
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                foreach (var m in ModelState.Values)
                {
                    foreach (var error in m.Errors)
                    {
                        var errorMessage = error.ErrorMessage;
                        Console.WriteLine(errorMessage);
                    }
                }
                await PopulateDropdowns();
                return View(product);
            }

            if (!await SupplierAndCategoryExist(product))
            {
                ModelState.AddModelError("", "Invalid Category or Supplier");
                await PopulateDropdowns();

                return View(product);
            }
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            /*
            var cachedProducts = _cache.Get<List<Product>>("Products");
            cachedProducts?.Add(product);*/
            _cache.Remove("ProductCount");
            _cache.Remove("Products");
            return RedirectToAction(nameof(Index));
        }
        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _cache.GetOrCreateAsync($"Product-{id}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                return await _context.Products.Include(p => p.Category).Include(p => p.Supplier).FirstOrDefaultAsync(p => p.Id == id);
            });


            if (product is null) return NotFound();
            await PopulateDropdowns();

            return View(product);
        }
        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (product.Id != id) return BadRequest();

            if (!ModelState.IsValid)
            {
                foreach (var m in ModelState.Values)
                {
                    foreach (var error in m.Errors)
                    {
                        var errorMessage = error.ErrorMessage;
                        Console.WriteLine(errorMessage);
                    }
                }
                await PopulateDropdowns();
                return View(product);
            }

            if (!await SupplierAndCategoryExist(product))
            {
                ModelState.AddModelError("", "Invalid Category or Supplier");
                await PopulateDropdowns();

                return View(product);
            }

            var trackedProduct = await _context.Products.Include(p => p.Category).Include(p => p.Supplier).FirstOrDefaultAsync(p => p.Id == product.Id);

            if (trackedProduct is null) return NotFound();

            trackedProduct.Name = product.Name;
            trackedProduct.Quantity = product.Quantity;
            trackedProduct.Price = product.Price;
            trackedProduct.CategoryId = product.CategoryId;
            trackedProduct.SupplierId = product.SupplierId;

            await _context.SaveChangesAsync();
            _cache.Remove($"Product-{id}");
            var cached = _cache.Get<List<Product>>("Products");
            if (cached != null)
            {
                var index = cached.FindIndex(p => p.Id == trackedProduct.Id);
                if (index >= 0)
                    cached[index] = trackedProduct;
            }
            else
            {
                _cache.Remove("Products");
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpGet("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _cache.GetOrCreateAsync($"Product-{id}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                return await _context.Products.FindAsync(id);
            });

            if (product is null) return NotFound();

            return View(product);
        }
        [HttpPost("delete/{id:int}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product is null) return NotFound();
            bool hasOrderItems = await _context.OrderItems
                                 .AnyAsync(oi => oi.ProductId == id);

            if (hasOrderItems)
            {
                ModelState.AddModelError(string.Empty, "Can't delete the product");
                return View(product);
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            _cache.Remove($"Product-{id}");
            _cache.Remove("Products");
            return RedirectToAction(nameof(Index));
        }
    }
}