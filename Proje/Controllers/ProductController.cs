using Microsoft.AspNetCore.Mvc;
using Proje.Models;

namespace Proje.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProjeDbContext _context;

        public ProductController(ProjeDbContext context)
        {
            _context = context;
        }

        private int GetCustomerId()
        {
            return HttpContext.Session.GetInt32("UserId") ?? 1;
        }

        public IActionResult Index()
        {
            var products = _context.Products.Where(x => x.IsActive).ToList();
            return View(products);
        }

        [HttpPost]
        public IActionResult AddToCart(int productId)
        {
            int customerId = GetCustomerId();

            var cart = _context.Carts.FirstOrDefault(x => x.CustomerId == customerId);
            if (cart == null)
            {
                cart = new Cart
                {
                    CustomerId = customerId,
                    CreatedAt = DateTime.Now
                };
                _context.Carts.Add(cart);
                _context.SaveChanges();
            }

            var item = _context.CartItems
                .FirstOrDefault(x => x.CartId == cart.Id && x.ProductId == productId);

            if (item == null)
            {
                _context.CartItems.Add(new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = 1,
                    CreatedAt = DateTime.Now
                });
            }
            else
            {
                item.Quantity += 1;
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
