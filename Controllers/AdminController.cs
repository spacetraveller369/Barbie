using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BarbieShopApp.Data;
using BarbieShopApp.Models;

namespace BarbieShopApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        public static string NotificationEmail = "info@barbieshop.com";

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.NotificationEmail = NotificationEmail;
            var ads = await _context.AdBlocks.ToListAsync();
            return View(ads);
        }

        [HttpPost]
        public IActionResult UpdateEmail(string newEmail)
        {
            if (!string.IsNullOrWhiteSpace(newEmail))
            {
                NotificationEmail = newEmail;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> AddAd(string pageName, string imageUrl, string? targetUrl)
        {
            if (!string.IsNullOrWhiteSpace(pageName) && !string.IsNullOrWhiteSpace(imageUrl))
            {
                var ad = new AdBlock { PageName = pageName, ImageUrl = imageUrl, TargetUrl = targetUrl };
                _context.AdBlocks.Add(ad);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAd(int id)
        {
            var ad = await _context.AdBlocks.FindAsync(id);
            if (ad != null)
            {
                _context.AdBlocks.Remove(ad);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}