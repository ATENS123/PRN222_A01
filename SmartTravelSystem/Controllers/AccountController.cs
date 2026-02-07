using Microsoft.AspNetCore.Mvc;
using SmartTravelSystem.Models;

namespace SmartTravelSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly DbtravelCenterContext _context;

        public AccountController(DbtravelCenterContext context)
        {
            _context = context;
        }

        // GET: Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string code, string password)
        {
            var user = _context.Customers.FirstOrDefault(c => c.Code == code && c.Password == password);
            if (user == null)
            {
                ViewBag.Error = "Invalid code or password";
                return View();
            }

            // store minimal info in session
            HttpContext.Session.SetInt32("CustomerId", user.CustomerId);
            HttpContext.Session.SetString("CustomerName", user.FullName);

            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
    }
}
