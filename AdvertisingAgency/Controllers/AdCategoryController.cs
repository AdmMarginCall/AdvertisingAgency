
using AdvertisingAgency.Data;
using AdvertisingAgency.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdvertisingAgency.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class AdCategoryController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdCategoryController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Просмотр категорий
    public async Task<IActionResult> Index()
    {
        var categories = await _context.AdCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(categories);
    }

    // Открытие формы создания
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // Создание категории
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdCategory model)
    {
        if (!ModelState.IsValid)
            return View(model);

        _context.AdCategories.Add(new AdCategory
        {
            Name = model.Name,
            Description = model.Description
        });

        await _context.SaveChangesAsync();

        TempData["Success"] = "Категория успешно создана!";

        return RedirectToAction(nameof(Index));
    }

    // Открытие формы редактирования
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _context.AdCategories.FindAsync(id);

        if (category == null)
            return NotFound();

        return View(category);
    }

    // Сохранение изменений
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id, string name, string? description)
    {
        var category = await _context.AdCategories.FindAsync(id);

        if (category == null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
        {
            ModelState.AddModelError(
                "Name", "Введите название до 100 символов.");
            return View(category);
        }

        if (description?.Length > 500)
        {
            ModelState.AddModelError(
                "Description", "Описание не должно превышать 500 символов.");
            return View(category);
        }

        category.Name = name.Trim();
        category.Description = description?.Trim();

        await _context.SaveChangesAsync();

        TempData["Success"] = "Категория обновлена!";

        return RedirectToAction(nameof(Index));
    }

    // Удаление категории
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.AdCategories
            .Include(c => c.Orders)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
            return NotFound();

        if (category.Orders.Any())
        {
            TempData["Error"] =
                "Нельзя удалить категорию, которая используется в заказах.";

            return RedirectToAction(nameof(Index));
        }

        _context.AdCategories.Remove(category);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Категория удалена!";

        return RedirectToAction(nameof(Index));
    }
}
