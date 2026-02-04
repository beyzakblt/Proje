using Microsoft.AspNetCore.Mvc;
using Proje.Models;

namespace Proje.Controllers
{
    public class AdminDashboardController : Controller
    {
        private readonly ProjeDbContext _context;

        public AdminDashboardController(ProjeDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var today = DateTime.Today;

            ViewBag.TotalOrders = _context.Orders.Count();
            ViewBag.TotalRevenue = _context.Orders.Sum(x => x.TotalPrice);
            ViewBag.TodayOrders = _context.Orders.Count(x => x.CreatedAt.Date == today);

            ViewBag.RecentOrders = _context.Orders
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .ToList();

            return View();
        }
    }
}
