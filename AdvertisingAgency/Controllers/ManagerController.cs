
using AdvertisingAgency.Data;
using AdvertisingAgency.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdvertisingAgency.Controllers;

[Authorize(Roles = "Admin")]
public class ManagerController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public ManagerController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Список менеджеров
    public async Task<IActionResult> Index()
    {
        var managers = await _context.Managers
            .Include(m => m.User)
            .AsNoTracking()
            .OrderBy(m => m.FullName)
            .ToListAsync();

        return View(managers);
    }

    // Открытие формы создания менеджера
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // Сохранение нового менеджера
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ManagerCreateViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Создаём учётную запись
        var user = new IdentityUser
        {
            UserName = model.Email,
            Email = model.Email,
            PhoneNumber = model.Phone,
            EmailConfirmed = true
        };

        var userResult = await _userManager.CreateAsync(
            user, model.Password);

        if (!userResult.Succeeded)
        {
            foreach (var error in userResult.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        // Назначаем роль менеджера
        var roleResult = await _userManager.AddToRoleAsync(
            user, "Manager");

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            foreach (var error in roleResult.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        // Создаём профиль менеджера
        var manager = new Manager
        {
            UserId = user.Id,
            FullName = model.FullName,
            Phone = model.Phone
        };

        try
        {
            _context.Managers.Add(manager);
            await _context.SaveChangesAsync();
        }
        catch
        {
            // Если профиль не сохранился,
            // удаляем созданную учётную запись
            await _userManager.DeleteAsync(user);

            ModelState.AddModelError(
                "",
                "Не удалось сохранить данные менеджера.");

            return View(model);
        }

        TempData["Success"] = "Менеджер успешно создан!";

        return RedirectToAction(nameof(Index));
    }
}
