using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZiyaliDairyMVC.Data;

namespace ZiyaliDairyMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var featuredProducts = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive)
                .Take(4)
                .ToListAsync();

            return View(featuredProducts);
        }

        public IActionResult About()
        {
            return View();
        }
    }
}
