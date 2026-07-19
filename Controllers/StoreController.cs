using AgriCoop.Data;
using AgriCoop.Models;
using AgriCoop.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriCoop.Controllers
{
    public class StoreController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public StoreController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? searchTerm, string? type)
        {
            var products = _context.Products.AsQueryable();
            var services = _context.Services.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                products = products.Where(p => p.Name.Contains(searchTerm));
                services = services.Where(s => s.Name.Contains(searchTerm));
            }

            if (type == "product")
            {
                services = services.Where(s => false);
            }
            else if (type == "service")
            {
                products = products.Where(p => false);
            }

            StoreViewModel vm = new StoreViewModel
            {
                Products = await products.ToListAsync(),
                Services = await services.ToListAsync()
            };

            ViewBag.CurrentSearch = searchTerm;
            ViewBag.CurrentType = type;

            return View(vm);
        }

        public async Task<IActionResult> ProductDetails(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        public async Task<IActionResult> ServiceDetails(int id)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
                return NotFound();

            return View(service);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> BookService(Booking booking)
        {
            booking.UserId = _userManager.GetUserId(User);

            ModelState.Remove(nameof(Booking.UserId));

            if (ModelState.IsValid)
            {
                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "تم حجز الموعد بنجاح.";

                return RedirectToAction(nameof(ServiceDetails), new { id = booking.ServiceId });
            }

            var service = await _context.Services.FindAsync(booking.ServiceId);

            if (service == null)
                return NotFound();

            return View("ServiceDetails", service);
        }
    }
}