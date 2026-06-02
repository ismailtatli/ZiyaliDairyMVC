using Microsoft.AspNetCore.Mvc;
using ZiyaliDairyMVC.Data;
using ZiyaliDairyMVC.Models;

namespace ZiyaliDairyMVC.Controllers
{
    public class ContactController : Controller
    {
        private readonly AppDbContext _context;

        public ContactController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(ContactMessage contactMessage)
        {
            if (ModelState.IsValid)
            {
                contactMessage.CreatedAt = DateTime.Now;

                _context.ContactMessages.Add(contactMessage);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Mesajınız başarıyla gönderildi.";
                return RedirectToAction("Index");
            }

            return View(contactMessage);
        }
    }
}