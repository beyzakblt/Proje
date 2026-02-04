using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proje.Models;
using Proje.Models.ViewModels;

namespace Proje.Controllers
{
    public class CartController : Controller
    {
        private readonly ProjeDbContext _context;

        public CartController(ProjeDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Add(int productId)
        {
            var product = _context.Products.Find(productId);
            if (product == null) return NotFound();

            var cartItem = _context.CartItems
                .FirstOrDefault(x => x.ProductId == productId);

            if (cartItem == null)
            {
                cartItem = new CartItem
                {
                    ProductId = product.Id,
                    Quantity = 1
                };
                _context.CartItems.Add(cartItem);
            }
            else
            {
                cartItem.Quantity++;
            }

            _context.SaveChanges();
            return RedirectToAction("Index", "Product");
        }

        public IActionResult Index()
        {
            var cartItems = _context.CartItems
                .Include(x => x.Product)
                .ToList();

            var vm = cartItems.Select(x => new CartItemVM
            {
                CartItemId = x.Id,
                ProductId = x.ProductId,
                ProductName = x.Product.Name,
                UnitPrice = x.Product.Price,
                Quantity = x.Quantity
            }).ToList();

            return View(vm);
        }

        public IActionResult Remove(int id)
        {
            var item = _context.CartItems.Find(id);
            if (item == null) return NotFound();

            _context.CartItems.Remove(item);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
