using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using InventoryAndOrderManagementSystem.Models;
using InventoryAndOrderManagementSystem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace InventoryAndOrderManagementSystem.Controllers;

public class HomeController(MyAppContext myAppContext, IMemoryCache cache) : Controller
{
    private readonly MyAppContext _context = myAppContext;
    private readonly IMemoryCache _cache = cache;
    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount = await _cache.GetOrCreateAsync("ProductCount", async (entry) =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
            return await _context.Products.CountAsync();
        });
        ViewBag.CustomerCount = await _cache.GetOrCreateAsync("CustomerCount", async (entry) =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
            return await _context.Customers.CountAsync();
        });
        ViewBag.OrderCount = await _cache.GetOrCreateAsync("OrderCount", async (entry) =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
            return await _context.Orders.CountAsync();
        });
        ViewBag.LowStockCount = await _cache.GetOrCreateAsync("LowStockCount", async (entry) =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
            return await _context.Products
            .CountAsync(p => p.Quantity <= 10);
        });
        ViewBag.RecentOrders = await _cache.GetOrCreateAsync("RecentOrders", async (entry) =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);
            return await _context.Orders
            .Include(o => o.Customer)
            .OrderByDescending(o => o.OrderDate)
            .Take(5)
            .ToListAsync();
        });

        return View();
    }
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
