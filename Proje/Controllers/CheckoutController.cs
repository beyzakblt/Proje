using Microsoft.AspNetCore.Mvc;
using Proje.Models;
using Proje.Models.ViewModels;

namespace Proje.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ProjeDbContext _context;

        public CheckoutController(ProjeDbContext context)
        {
            _context = context;
        }

        private int GetCustomerId()
        {
            return HttpContext.Session.GetInt32("UserId") ?? 1;
        }
        public IActionResult Index()
        {
            int customerId = GetCustomerId();
            var cart = _context.Carts.FirstOrDefault(x => x.CustomerId == customerId);

            if (cart == null)
            {
                var emptyVm = new CheckoutVM
                {
                    Items = new(),
                    SubTotal = 0,
                    ShippingFee = 0,
                    TotalPrice = 0
                };
                return View(emptyVm);
            }

            var items = (from ci in _context.CartItems
                         join p in _context.Products on ci.ProductId equals p.Id
                         where ci.CartId == cart.Id
                         select new CartItemVM
                         {
                             CartItemId = ci.Id,
                             ProductId = p.Id,
                             ProductName = p.Name,
                             UnitPrice = p.Price,
                             Quantity = ci.Quantity
                         }).ToList();

            var vm = new CheckoutVM
            {
                Items = items,
                SubTotal = items.Sum(x => x.TotalPrice),
                ShippingFee = 50,
                TotalPrice = items.Sum(x => x.TotalPrice) + 50
            };

            return View(vm);
        }


        //public IActionResult Index()
        //{
        //    int customerId = GetCustomerId();
        //    var cart = _context.Carts.FirstOrDefault(x => x.CustomerId == customerId);
        //    if (cart == null)
        //        return RedirectToAction("Index", "Cart");

        //    var items = (from ci in _context.CartItems
        //                 join p in _context.Products on ci.ProductId equals p.Id
        //                 where ci.CartId == cart.Id
        //                 select new CartItemVM
        //                 {
        //                     CartItemId = ci.Id,
        //                     ProductId = p.Id,
        //                     ProductName = p.Name,
        //                     UnitPrice = p.Price,
        //                     Quantity = ci.Quantity
        //                 }).ToList();

        //    var vm = new CheckoutVM
        //    {
        //        Items = items,
        //        SubTotal = items.Sum(x => x.TotalPrice),
        //        ShippingFee = 50,
        //        TotalPrice = items.Sum(x => x.TotalPrice) + 50
        //    };

        //    return View(vm);
        //}

        [HttpPost]
        public IActionResult PlaceOrder(string? notes)
        {
            int customerId = GetCustomerId();
            var cart = _context.Carts.FirstOrDefault(x => x.CustomerId == customerId);
            if (cart == null) return RedirectToAction("Index", "Cart");

            var cartItems = _context.CartItems.Where(x => x.CartId == cart.Id).ToList();
            if (!cartItems.Any()) return RedirectToAction("Index", "Cart");

            var products = _context.Products.ToList();

            decimal subTotal = 0;

            var order = new Order
            {
                CustomerId = customerId,
                OrderNumber = Guid.NewGuid().ToString("N")[..10],
                Status = "Pending",
                ShippingFee = 50,
                DiscountAmount = 0,
                CreatedAt = DateTime.Now
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            foreach (var item in cartItems)
            {
                var product = products.First(x => x.Id == item.ProductId);
                decimal total = product.Price * item.Quantity;
                subTotal += total;

                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = product.Id,
                    ProductNameSnapshot = product.Name,
                    UnitPrice = product.Price,
                    Quantity = item.Quantity,
                    TotalPrice = total,
                    CreatedAt = DateTime.Now
                });
            }

            order.SubTotal = subTotal;
            order.TotalPrice = subTotal + order.ShippingFee;
            order.Notes = notes;

            _context.CartItems.RemoveRange(cartItems);
            _context.SaveChanges();

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}
