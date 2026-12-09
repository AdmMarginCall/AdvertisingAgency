
using AdvertisingAgency.Data;
using AdvertisingAgency.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AdvertisingAgency.Controllers;

[Authorize(Roles = "Manager")]
public class AdvertisingOrderController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public AdvertisingOrderController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _context.AdvertisingOrders
            .Include(o => o.Client)
            .Include(o => o.Manager)
            .Include(o => o.AdCategory)
            .AsNoTracking()
            .OrderByDescending(o => o.Id)
            .ToListAsync();

        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadSelectListsAsync();

        return View(new AdvertisingOrderCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        AdvertisingOrderCreateViewModel model)
    {
        var userId = _userManager.GetUserId(User);

        var manager = await _context.Managers
            .FirstOrDefaultAsync(m => m.UserId == userId);

        if (manager == null)
        {
            return Forbid();
        }

        if (model.StartDate.Date < DateTime.Today)
        {
            ModelState.AddModelError(
                nameof(model.StartDate),
                "Дата начала не может быть раньше текущей даты.");
        }

        if (model.EndDate.Date < model.StartDate.Date)
        {
            ModelState.AddModelError(
                nameof(model.EndDate),
                "Дата окончания не может быть раньше даты начала.");
        }

        if (!await _context.Clients
            .AnyAsync(c => c.Id == model.ClientId))
        {
            ModelState.AddModelError(
                nameof(model.ClientId),
                "Выбранный клиент не найден.");
        }

        if (!await _context.AdCategories
            .AnyAsync(c => c.Id == model.AdCategoryId))
        {
            ModelState.AddModelError(
                nameof(model.AdCategoryId),
                "Выбранная категория не найдена.");
        }

        if (!ModelState.IsValid)
        {
            await LoadSelectListsAsync(
                model.ClientId, model.AdCategoryId);

            return View(model);
        }

        var order = new AdvertisingOrder
        {
            ClientId = model.ClientId,
            ManagerId = manager.Id,
            AdCategoryId = model.AdCategoryId,
            Title = model.Title.Trim(),
            Description = model.Description?.Trim(),
            StartDate = model.StartDate.Date,
            EndDate = model.EndDate.Date,
            Status = OrderStatus.New
        };

        _context.AdvertisingOrders.Add(order);

        await _context.SaveChangesAsync();

        TempData["Success"] =
            "Рекламный заказ успешно создан.";

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadSelectListsAsync(
        int? clientId = null,
        int? categoryId = null)
    {
        var clients = await _context.Clients
            .AsNoTracking()
            .OrderBy(c => c.FullName)
            .ToListAsync();

        var categories = await _context.AdCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        ViewBag.Clients = new SelectList(
            clients, "Id", "FullName", clientId);

        ViewBag.Categories = new SelectList(
            categories, "Id", "Name", categoryId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        var order = await _context.AdvertisingOrders
            .FindAsync(id);

        if (order == null)
        {
            return NotFound();
        }

        if (order.Status != OrderStatus.New)
        {
            TempData["Error"] =
                "Запустить можно только новый заказ.";

            return RedirectToAction(nameof(Index));
        }

        if (DateTime.Today < order.StartDate.Date ||
            DateTime.Today > order.EndDate.Date)
        {
            TempData["Error"] =
                "Запуск возможен только в период размещения рекламы.";

            return RedirectToAction(nameof(Index));
        }

        order.Status = OrderStatus.Active;

        await _context.SaveChangesAsync();

        TempData["Success"] =
            "Рекламная кампания успешно запущена.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var order = await _context.AdvertisingOrders
            .FindAsync(id);

        if (order == null)
        {
            return NotFound();
        }

        if (order.Status != OrderStatus.New)
        {
            TempData["Error"] =
                "Отменить можно только новый заказ.";

            return RedirectToAction(nameof(Index));
        }

        order.Status = OrderStatus.Cancelled;

        await _context.SaveChangesAsync();

        TempData["Success"] =
            "Рекламный заказ отменён.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        var order = await _context.AdvertisingOrders
            .FindAsync(id);

        if (order == null)
        {
            return NotFound();
        }

        if (order.Status != OrderStatus.Active)
        {
            TempData["Error"] =
                "Снять можно только активную рекламу.";

            return RedirectToAction(nameof(Index));
        }

        order.Status = OrderStatus.Completed;

        await _context.SaveChangesAsync();

        TempData["Success"] =
            "Реклама снята. Заказ завершён.";

        return RedirectToAction(nameof(Index));
    }

}
