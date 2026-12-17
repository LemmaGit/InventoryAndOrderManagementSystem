using InventoryAndOrderManagementSystem.Data;
using InventoryAndOrderManagementSystem.Enums;
using InventoryAndOrderManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace InventoryAndOrderManagementSystem.Controllers
{
    [Route("orders")]
    public class OrdersController(MyAppContext myAppContext, ILogger<OrdersController> logger, IMemoryCache cache) : Controller
    {
        private readonly MyAppContext _context = myAppContext;
        private readonly ILogger<OrdersController> _logger = logger;
        private readonly IMemoryCache _cache = cache;
        private async Task PopulateOrderForm()
        {
            ViewBag.CustomerId = new SelectList(await _cache.GetOrCreateAsync("DropDown-Customer", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                return await _context.Customers.ToListAsync();
            }), "Id", "Name");
            ViewBag.Products = await _cache.GetOrCreateAsync("DropDown-Products", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                return await _context.Products.AsNoTracking().ToListAsync();
            });
        }
        private async Task<IActionResult> ReturnWithError(Order order, string message, string field = "")
        {
            ModelState.AddModelError(field, message);
            await PopulateOrderForm();
            return View(order);
        }
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var orders = await _cache.GetOrCreateAsync("Orders", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                return await _context.Orders.Include(o => o.Customer).Include(o => o.OrderItems).ThenInclude(oi => oi.Product).ToListAsync();
            }
            );
            return View(orders);
        }
        [HttpGet("details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _cache.GetOrCreateAsync($"Order-{id}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                return await _context.Orders.Include(o => o.Customer).Include(o => o.OrderItems).ThenInclude(oi => oi.Product).FirstOrDefaultAsync(o => o.Id == id);
            });
            if (order is null) return NotFound();
            return View(order);
        }
        [HttpGet("create")]
        public async Task<IActionResult> Create()
        {
            await PopulateOrderForm();
            return View();
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create(Order order)
        {
            if (!ModelState.IsValid)
            {
                await PopulateOrderForm();
                return View(order);
            }

            if (!Enum.IsDefined(order.Status))
            {
                ModelState.AddModelError(nameof(order.Status), "Invalid order status.");
                return View(order);
            }

            var customer = await _context.Customers.FindAsync(order.CustomerId);
            if (customer is null) return BadRequest();

            if (order.OrderItems is null || order.OrderItems.Count == 0)
                return await ReturnWithError(order, "Please add at least one product to the order.");

            foreach (var item in order.OrderItems)
            {
                if (item.Quantity <= 0)
                    return await ReturnWithError(order, "Quantity must be greater than zero.");
                if (item.ProductId <= 0)
                    return await ReturnWithError(order, "Please select a product for every row.");
            }

            var productIds = order.OrderItems.Select(i => i.ProductId).Distinct().ToList();
            // These are products that are currently selected
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            // This condition is checking whether every Product ID submitted by the form corresponds to an actual product in the database.
            // if these 2 don't match, It means there is a product that is not in the DB but submitted via the form
            if (products.Count != productIds.Count)
                return await ReturnWithError(order, "One or more selected products do not exist.");

            foreach (var item in order.OrderItems)
            {
                var product = products[item.ProductId];
                Console.WriteLine($"{item.Quantity} = {product.Quantity}👍🏾👍🏾");

                if (item.Quantity > product.Quantity)
                    return await ReturnWithError(order, $"Insufficient stock for {product.Name}.");
            }

            foreach (var item in order.OrderItems)
            {
                var product = products[item.ProductId];

                item.UnitPrice = product.Price;
                product.Quantity -= item.Quantity;
            }

            order.OrderDate = DateTime.UtcNow;
            _context.Orders.Add(order);

            await _context.SaveChangesAsync();
            _cache.Remove("Orders");
            _cache.Remove("Products");
            //TODO:
            //! ALSO REMEMBER TO DELETE RELATED ENTRIES CACHE. like Product-{id}

            return RedirectToAction(nameof(Index));
        }
        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _cache.GetOrCreateAsync($"Order-{id}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                return await _context.Orders.Include(o => o.Customer).FirstOrDefaultAsync(o => o.Id == id);
            });
            if (order is null) return NotFound();
            return View(order);
        }
        [HttpPost("edit/{id:int}")]
        public async Task<IActionResult> Edit([Bind("Status")] Order order, int id)
        {
            if (!ModelState.IsValid) return View(order);
            if (!Enum.IsDefined(order.Status))
            {
                ModelState.AddModelError(nameof(order.Status), "Invalid order status.");
                return View(order);
            }
            var trackedOrder = await _context.Orders.Include(o => o.Customer).Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id);
            if (trackedOrder is null) return NotFound();
            trackedOrder.Status = order.Status;

            await _context.SaveChangesAsync();
            var cached = _cache.Get<List<Order>>("Orders");
            if (cached != null)
            {
                var index = cached.FindIndex(o => o.Id == trackedOrder.Id);
                if (index >= 0)
                    cached[index] = trackedOrder;
            }
            else
            {
                _cache.Remove("Orders");
            }
            _cache.Remove($"Order-{id}");
            return RedirectToAction(nameof(Index));
        }
        [HttpGet("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _cache.GetOrCreateAsync($"Order-{id}", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
                return await _context.Orders.Include(o => o.Customer).Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id);
            });
            if (order is null) return NotFound();

            return View(order);
        }
        [HttpPost("delete/{id:int}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.Include(o => o.Customer).Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id);
            if (order is null) return NotFound();
            if (order.Status != OrderStatus.Pending)
            {
                ModelState.AddModelError(string.Empty, "Only Pending orders can be deleted.");
                return View("Delete", order);
            }
            //Restore the ordered quantities to product stock.
            var productIds = order.OrderItems.Select(i => i.ProductId).Distinct().ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);
            foreach (var item in order.OrderItems)
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                    return BadRequest("An order item references a missing product.");

                product.Quantity += item.Quantity;
            }
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            _cache.Remove($"Order-{id}");
            _cache.Remove("Orders");
            return RedirectToAction(nameof(Index));
        }
    }
}