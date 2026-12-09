
using AdvertisingAgency.Data;
using AdvertisingAgency.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdvertisingAgency.Controllers;

[Authorize(Roles = "Client")]
public class ClientAreaController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public ClientAreaController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        var orders = await _context.AdvertisingOrders
            .Where(o => o.Client.UserId == userId)
            .Include(o => o.AdCategory)
            .AsNoTracking()
            .OrderByDescending(o => o.StartDate)
            .ToListAsync();

        return View(orders);
    }
}
