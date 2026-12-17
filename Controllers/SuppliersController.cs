using InventoryAndOrderManagementSystem.Data;
using InventoryAndOrderManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryAndOrderManagementSystem.Controllers
{
    [Route("suppliers")]
    public class SuppliersController(MyAppContext context, ILogger<SuppliersController> logger) : Controller
    {
        private readonly MyAppContext _context = context;
        private readonly ILogger<SuppliersController> _logger = logger;

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var suppliers = await _context.Suppliers.Include(s => s.Products).ToListAsync();
            _logger.LogInformation("Fetched {Count} suppliers from the database.", suppliers.Count);
            return View(suppliers);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var supplier = await _context.Suppliers.Include(s => s.Products).FirstOrDefaultAsync(s => s.Id == id);
            if (supplier is null) return NotFound();
            return View(supplier);
        }
        [HttpGet("create")]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create([Bind("Name,Phone,Email")] Supplier supplier)
        {
            if (!ModelState.IsValid) return View(supplier);

            var emailExists = await _context.Suppliers
     .AnyAsync(s => s.Email == supplier.Email);

            if (emailExists)
            {
                ModelState.AddModelError(nameof(supplier.Email), "This email address is already registered.");
            }

            var phoneExists = await _context.Suppliers
                .AnyAsync(s => s.Phone == supplier.Phone);

            if (phoneExists)
            {
                ModelState.AddModelError(nameof(supplier.Phone), "This phone number is already registered.");
            }



            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }
        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier is null) return NotFound();

            return View(supplier);
        }
        [HttpPost("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Phone,Email")] Supplier supplier)
        {

            var emailExists = await _context.Suppliers
                .AnyAsync(s => s.Email == supplier.Email && s.Id != supplier.Id);

            if (emailExists)
            {
                ModelState.AddModelError(nameof(supplier.Email), "This email address is already registered.");
            }

            var phoneExists = await _context.Suppliers
                .AnyAsync(s => s.Phone == supplier.Phone && s.Id != supplier.Id);

            if (phoneExists)
            {
                ModelState.AddModelError(nameof(supplier.Phone), "This phone number is already registered.");
            }
            Console.WriteLine(supplier.Id + " 🥹 " + supplier.Email + " ☹️ " + id);
            if (!ModelState.IsValid) return View(supplier);
            // The supplier object here is a new instance created by the model binder from the form data
            _context.Suppliers.Update(supplier);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }
        [HttpGet("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier is null) return NotFound();

            return View(supplier);
        }
        [HttpPost("delete/{id:int}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var supplier = await _context.Suppliers
         .Include(c => c.Products)
         .FirstOrDefaultAsync(supplier => supplier.Id == id);
            if (supplier is null)
                return NotFound();
            if (supplier.Products.Any())
            {
                ModelState.AddModelError(string.Empty,
                    "The supplier cannot be deleted because it still has products assigned to it.");

                return View("Delete", supplier);
            }
            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}