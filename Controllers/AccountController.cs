using IpoFormPrinting.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IpoFormPrinting.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Opens the Login page
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Runs when you click the Login button
        [HttpPost]
        public async Task<IActionResult> Login(string uName, string uPass)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UName == uName && u.UPass == uPass);

            if (user != null)
            {
                // Save user details in Session
                HttpContext.Session.SetString("UserId", user.Id.ToString());
                HttpContext.Session.SetString("UserName", user.UName ?? "");
                HttpContext.Session.SetString("UserMobile", user.UMobno ?? "");
                HttpContext.Session.SetString("UserEmail", user.UEmailId ?? "");

                // Redirect to Home page so the new logged-in menu appears
                return RedirectToAction("Index", "Home");
            }

            ViewBag.ErrorMessage = "Wrong user name and password";
            return View();
        }

        // Runs when you click the Logout button
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
