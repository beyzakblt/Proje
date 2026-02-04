using Microsoft.AspNetCore.Mvc;
using Proje.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace Proje.Controllers
{
    public class AccountController : Controller
    {
        private readonly ProjeDbContext _context;

        public AccountController(ProjeDbContext context)
        {
            _context = context;
        }

        // -------- LOGIN --------
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Accounts
                .FirstOrDefault(x => x.Username == username && x.PasswordHash == password && x.IsActive);

            if (user == null)
            {
                ViewBag.Error = "Kullanıcı adı veya şifre hatalı.";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Username", user.Username);

            return RedirectToAction("Index", "Home");
        }

        // -------- REGISTER --------
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Account model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Accounts.Add(model);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        // -------- LOGOUT --------
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
