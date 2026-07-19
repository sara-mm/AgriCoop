using AgriCoop.Data;
using AgriCoop.Models;
using AgriCoop.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriCoop.Controllers
{
    [Authorize]
    public class MyRequestsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MyRequestsController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            MyRequestsViewModel vm = new MyRequestsViewModel
            {
                Orders = await _context.Orders
                    .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                    .Where(o => o.UserId == user.Id)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync(),

                Bookings = await _context.Bookings
                    .Include(b => b.Service)
                    .Where(b => b.UserId == user.Id)
                    .OrderByDescending(b => b.BookingDate)
                    .ToListAsync()
            };

            return View(vm);
        }
    }
}