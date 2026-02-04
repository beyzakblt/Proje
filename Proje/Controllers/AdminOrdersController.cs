using Microsoft.AspNetCore.Mvc;
using Proje.Models;

namespace Proje.Controllers
{
    public class AdminOrdersController : Controller
    {
        private readonly ProjeDbContext _context;

        public AdminOrdersController(ProjeDbContext context)
        {
            _context = context;
        }

        // Sipariş listesi
        public IActionResult Index()
        {
            var orders = _context.Orders.OrderByDescending(x => x.CreatedAt).ToList();
            return View(orders);
        }

        // Sipariş detay
        public IActionResult Details(int id)
        {
            var order = _context.Orders.FirstOrDefault(x => x.Id == id);
            if (order == null) return NotFound();

            var items = _context.OrderItems.Where(x => x.OrderId == id).ToList();
            ViewBag.Items = items;

            return View(order);
        }

        // Status güncelle
        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            var order = _context.Orders.FirstOrDefault(x => x.Id == id);
            if (order == null) return NotFound();

            order.Status = status;
            _context.SaveChanges();

            return RedirectToAction("Details", new { id });
        }
    }
}
