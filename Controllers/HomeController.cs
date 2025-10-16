using Microsoft.AspNetCore.Mvc;
using storecare.Models;

namespace storecare.Controllers
{
    public class HomeController : Controller
    {
        private readonly StoreCareDBcontext _context;

        public HomeController(StoreCareDBcontext Context)
        {
            _context = Context;
        }

        // Default Home Page
        public IActionResult Index()
        {
            return View();
        }

        // Simulated login check — replace with your actual authentication
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            // 🔹 Check SuperAdmin
            var superAdmin = _context.SuperAdmins.FirstOrDefault(s => s.Email == email && s.Password == password && s.IsActive);
            if (superAdmin != null)
            {
                HttpContext.Session.SetString("Role", "SuperAdmin");
                HttpContext.Session.SetString("UserName", superAdmin.FullName);
                return RedirectToAction("SuperAdminDashboard");
            }

            // 🔹 Check StoreAdmin
            var storeAdmin = _context.StoreAdmins.FirstOrDefault(a => a.Email == email && a.Password == password && a.IsActive);
            if (storeAdmin != null)
            {
                HttpContext.Session.SetString("Role", "StoreAdmin");
                HttpContext.Session.SetString("UserName", storeAdmin.FullName);
                return RedirectToAction("StoreAdminDashboard");
            }

            ViewBag.Error = "Invalid email or password.";
            return View("Index");
        }

        // 🔹 SuperAdmin Dashboard
        public IActionResult SuperAdminDashboard()
        {
            ViewBag.Role = "SuperAdmin";
            ViewBag.Name = HttpContext.Session.GetString("UserName");
            ViewBag.TotalStores = _context.Stores.Count(s => !s.IsDeleted);
            ViewBag.TotalProducts = _context.Products.Count(p => !p.IsDeleted);
            ViewBag.TotalAdmins = _context.StoreAdmins.Count(a => !a.IsDeleted);

            return View();
        }

        // 🔹 StoreAdmin Dashboard
        public IActionResult StoreAdminDashboard()
        {
            ViewBag.Role = "StoreAdmin";
            ViewBag.Name = HttpContext.Session.GetString("UserName");
            ViewBag.MyProducts = _context.StoreProducts.Count(p => p.IsActive);
            ViewBag.MyCategories = _context.StoreCategories.Count(c => c.IsActive);

            return View();
        }

        // 🔹 Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
