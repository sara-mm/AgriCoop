using AgriCoop.Data;
using AgriCoop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriCoop.Controllers
{
    [Authorize]
    public class FarmController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FarmController(AppDbContext context,
                              UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // =========================
        // Create Farm
        // =========================

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Farm farm)
{
    ModelState.Remove(nameof(Farm.UserId));

    if (ModelState.IsValid)
    {
        var user = await _userManager.GetUserAsync(User);

        farm.UserId = user.Id;

        _context.Farms.Add(farm);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Home");
    }

    return View(farm);
}

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);

            var farm = await _context.Farms
                                     .FirstOrDefaultAsync(f => f.UserId == user.Id);

            if (farm == null)
            {
                return RedirectToAction("Create");
            }

            return View(farm);
        }

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(Farm farm)
{
    ModelState.Remove(nameof(Farm.UserId));

    if (ModelState.IsValid)
    {
        var user = await _userManager.GetUserAsync(User);

        farm.UserId = user.Id;

        _context.Farms.Update(farm);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Home");
    }

    return View(farm);
}


[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Delete()
{
    var user = await _userManager.GetUserAsync(User);

    var farm = await _context.Farms
                             .FirstOrDefaultAsync(f => f.UserId == user.Id);

    if (farm != null)
    {
        _context.Farms.Remove(farm);
        await _context.SaveChangesAsync();
    }

    return RedirectToAction("Create");
}
    }
}