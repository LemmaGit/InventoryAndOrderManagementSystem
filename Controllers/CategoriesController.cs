using InventoryAndOrderManagementSystem.Data;
using InventoryAndOrderManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace InventoryAndOrderManagementSystem.Controllers
{
    [Route("categories")]
    public class CategoriesController(MyAppContext myAppContext, IMemoryCache cache) : Controller
    {
        private readonly MyAppContext _context = myAppContext;
        private readonly IMemoryCache _cache = cache;
        [Route("")]
        public async Task<IActionResult> Index()
        {
            if (!_cache.TryGetValue("Categories", out List<Category>? categories))
            {
                categories = await _context.Categories.Include(c => c.Products).ToListAsync();
                _cache.Set("Categories", categories, TimeSpan.FromMinutes(30));
            }

            return View(categories);

        }
        [HttpGet("details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            if (!_cache.TryGetValue($"Category-{id}", out Category? category))
            {
                category = await _context.Categories.Include(c => c.Products).FirstOrDefaultAsync(s => s.Id == id);

                _cache.Set($"Category-{id}", category, TimeSpan.FromMinutes(30));
                if (category is null) return NotFound();
            }
            if (category is null) return NotFound();

            return View(category);
        }
        [HttpGet("create")]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create([Bind("Name,Description")] Category category)
        {
            if (!ModelState.IsValid) return View(category);
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            _cache.Remove("Categories");
            return RedirectToAction(nameof(Index));
        }
        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category is null) return NotFound();
            return View(category);
        }
        [HttpPost("edit/{id:int}")]
        public async Task<IActionResult> Edit([Bind("Id,Name,Description")] Category category)
        {
            if (!ModelState.IsValid) return View(category);
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
            // Since we are not featching from DB, We can't Include naviagtion properties and use them to replace the old Category in the cache.
            _cache.Remove("Categories");
            return RedirectToAction(nameof(Index));
        }
        [HttpGet("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!_cache.TryGetValue($"Category-{id}", out Category? category))
            {
                category = await _context.Categories.FindAsync(id);
                _cache.Set($"Category-{id}", category);
            }
            if (category is null) return NotFound();
            return View(category);
        }
        [HttpPost("delete/{id:int}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories
         .Include(c => c.Products)
         .FirstOrDefaultAsync(c => c.Id == id);

            if (category is null)
                return NotFound();

            if (category.Products.Any())
            {
                ModelState.AddModelError(string.Empty,
                    "This category cannot be deleted because it still has products assigned to it.");

                return View("Delete", category);
            }
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            _cache.Remove($"Category-{id}");
            _cache.Remove("Categories");
            return RedirectToAction(nameof(Index));
        }
    }

}