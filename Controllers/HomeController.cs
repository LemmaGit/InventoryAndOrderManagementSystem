using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using InventoryAndOrderManagementSystem.Models;
using InventoryAndOrderManagementSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryAndOrderManagementSystem.Controllers;

public class HomeController(MyAppContext myAppContext) : Controller
{
    private readonly MyAppContext _context = myAppContext;
    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        ViewBag.ProductCount = await _context.Products.CountAsync();
        ViewBag.CustomerCount = await _context.Customers.CountAsync();
        ViewBag.OrderCount = await _context.Orders.CountAsync();


        ViewBag.LowStockCount = await _context.Products
            .CountAsync(p => p.Quantity <= 10);

        ViewBag.RecentOrders = await _context.Orders
            .Include(o => o.Customer)
            .OrderByDescending(o => o.OrderDate)
            .Take(5)
            .ToListAsync();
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
