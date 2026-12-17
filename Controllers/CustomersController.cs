using InventoryAndOrderManagementSystem.Data;
using InventoryAndOrderManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace InventoryAndOrderManagementSystem.Controllers
{
    [Route("customers")]
    public class CustomersController(MyAppContext myAppContext, IMemoryCache cache) : Controller
    {
        private readonly MyAppContext _context = myAppContext;
        private readonly IMemoryCache _cache = cache;
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {

            if (!_cache.TryGetValue("Customers", out List<Customer>? customers))
            {
                customers = await _context.Customers.ToListAsync();
                _cache.Set("Customers", customers, TimeSpan.FromMinutes(30));
            }
            return View(customers);
        }
        [HttpGet("details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            if (!_cache.TryGetValue($"Customer-{id}", out Customer? customer))
            {
                customer = await _context.Customers.Include(c => c.Orders).FirstOrDefaultAsync(c => c.Id == id);
                _cache.Set($"Customer-{id}", customer, TimeSpan.FromMinutes(30));
            }
            if (customer is null) return NotFound();
            return View(customer);
        }
        [HttpGet("create")]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (!ModelState.IsValid) return View(customer);
            var emailExistsInCustomers = await _context.Customers.AnyAsync(c => c.Email == customer.Email);
            var emailExistsInSuppliers = await _context.Suppliers.AnyAsync(s => s.Email == customer.Email);
            if (emailExistsInCustomers || emailExistsInSuppliers)
            {
                ModelState.AddModelError(nameof(customer.Email), "Email is already taken!!");
                return View(customer);
            }
            var phoneExistsInCustomers = await _context.Customers
                .AnyAsync(c => c.Phone == customer.Phone);
            var phoneExistsInSuppliers = await _context.Suppliers
                .AnyAsync(s => s.Phone == customer.Phone);
            Console.WriteLine(phoneExistsInSuppliers + "💪💪");

            if (phoneExistsInCustomers || phoneExistsInSuppliers)
            {
                ModelState.AddModelError(nameof(customer.Phone), "This phone number is already registered.");
                return View(customer);
            }
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            _cache.Remove("Customers");
            return RedirectToAction(nameof(Index));
        }
        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            if (!_cache.TryGetValue($"Customer-{id}", out Customer? customer))
            {
                customer = await _context.Customers.FindAsync(id);
                _cache.Set($"Customer-{id}", customer, TimeSpan.FromMinutes(30));
            }
            if (customer is null) return NotFound();
            return View(customer);
        }
        [HttpPost("edit/{id:int}")]
        public async Task<IActionResult> Edit(Customer customer, int id)
        {
            if (!ModelState.IsValid) return View(customer);

            var tracedCustomer = await _context.Customers.FindAsync(customer.Id);

            if (tracedCustomer is null) return NotFound();

            var emailExistsInCustomers = await _context.Customers.AnyAsync(c => c.Email == customer.Email && c.Id != tracedCustomer.Id);

            var emailExistsInSuppliers = await _context.Suppliers.AnyAsync(s => s.Email == customer.Email && s.Id != tracedCustomer.Id);
            if (emailExistsInCustomers || emailExistsInSuppliers)
            {
                ModelState.AddModelError(nameof(customer.Email), "Email is already taken!!");
                return View(customer);
            }
            var phoneExistsInCustomers = await _context.Customers
                .AnyAsync(c => c.Phone == customer.Phone && c.Id != customer.Id);
            var phoneExistsInSuppliers = await _context.Suppliers
                .AnyAsync(s => s.Phone == customer.Phone && s.Id != customer.Id);

            if (phoneExistsInCustomers || phoneExistsInSuppliers)
            {
                ModelState.AddModelError(nameof(customer.Phone), "This phone number is already registered.");
                return View(customer);
            }
            if (customer is null) return NotFound();
            tracedCustomer.Email = customer.Email;
            tracedCustomer.Name = customer.Name;
            tracedCustomer.Phone = customer.Phone;
            await _context.SaveChangesAsync();

            var cached = _cache.Get<List<Customer>>("Customers");
            if (cached != null)
            {
                var index = cached.FindIndex(c => c.Id == tracedCustomer.Id);
                if (index >= 0)
                    cached[index] = tracedCustomer;
            }
            else
            {
                _cache.Remove("Customers");
            }
            _cache.Remove($"Customer-{id}");
            return RedirectToAction(nameof(Index));
        }
        [HttpGet("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!_cache.TryGetValue($"Customer-{id}", out Customer? customer))
            {
                customer = await _context.Customers.FindAsync(id);
                _cache.Set($"Customer-{id}", customer, TimeSpan.FromMinutes(30));
            }
            if (customer is null) return NotFound();
            return View(customer);
        }
        [HttpPost("delete/{id:int}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer is null) return NotFound();
            var customerWithOrders = await _context.Orders.AnyAsync(o => o.CustomerId == customer.Id);
            if (customerWithOrders)
            {
                ModelState.AddModelError(string.Empty, "Can't delete customer with Order!!");
                return View("Delete", customer);
            }
            if (customer is null) return NotFound();
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            _cache.Remove($"Customer-{id}");
            _cache.Remove("Customers");
            return RedirectToAction(nameof(Index));
        }
    }
}