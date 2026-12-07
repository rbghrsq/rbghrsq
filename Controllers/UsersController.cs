using IpoFormPrinting.Data;
using IpoFormPrinting.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IpoFormPrinting.Controllers
{
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Helper: Check if user is logged in
        private bool IsLoggedIn() => !string.IsNullOrEmpty(HttpContext.Session.GetString("UserName"));

        // 1. VIEW ALL USERS (My Profile List)
        public async Task<IActionResult> Index()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var users = await _context.Users.ToListAsync();
            return View(users);
        }

        // 2. ADD NEW USER (GET - Opens Form)
        [HttpGet]
        public IActionResult Create()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            return View();
        }

        // 2. ADD NEW USER (POST - Saves to SQL)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(User user)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // 3. EDIT USER (GET - Opens Form with existing data)
        [HttpGet]
        public async Task<IActionResult> Edit(decimal id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            return View(user);
        }

        // 3. EDIT USER (POST - Updates SQL)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, User user)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");
            if (id != user.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(user);
                await _context.SaveChangesAsync();

                // If the logged-in user edited their own profile, update the top navbar info immediately
                if (HttpContext.Session.GetString("UserId") == user.Id.ToString())
                {
                    HttpContext.Session.SetString("UserName", user.UName ?? "");
                    HttpContext.Session.SetString("UserMobile", user.UMobno ?? "");
                    HttpContext.Session.SetString("UserEmail", user.UEmailId ?? "");
                }

                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // 4. DELETE USER (GET - Opens Confirmation Page)
        [HttpGet]
        public async Task<IActionResult> Delete(decimal id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var user = await _context.Users.FirstOrDefaultAsync(m => m.Id == id);
            if (user == null) return NotFound();

            return View(user);
        }

        // 4. DELETE USER (POST - Removes from SQL)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
