using Microsoft.AspNetCore.Mvc;
using Proje.Models;
using System.Diagnostics;

namespace Proje.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            return View();
        }
        public IActionResult Test()
        {
            HttpContext.Session.SetString("test", "ok");
            return Content(HttpContext.Session.GetString("test"));
        }



    }
}
