using InventoryAndOrderManagementSystem.Data;
using InventoryAndOrderManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryAndOrderManagementSystem.Controllers
{
    [Route("categories")]
    public class CategoriesController(MyAppContext myAppContext) : Controller
    {
        private readonly MyAppContext _context = myAppContext;
        [Route("")]
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories.Include(c => c.Products).ToListAsync();
            return View(categories);
        }
        [HttpGet("details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var category = await _context.Categories.Include(c => c.Products).FirstOrDefaultAsync(s => s.Id == id);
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
            return RedirectToAction(nameof(Index));
        }
        [HttpGet("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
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
            Console.WriteLine(category.Products + "🤣");

            if (category.Products.Any())
            {
                ModelState.AddModelError(string.Empty,
                    "This category cannot be deleted because it still has products assigned to it.");

                return View("Delete", category);
            }
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }

}