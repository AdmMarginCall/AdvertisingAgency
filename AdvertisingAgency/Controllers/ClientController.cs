
using AdvertisingAgency.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using AdvertisingAgency.Models;

namespace AdvertisingAgency.Controllers;

[Authorize(Roles = "Manager")]
public class ClientController : Controller
{
    private readonly ApplicationDbContext _context;

    public ClientController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var clients = await _context.Clients
            .Include(c => c.User)
            .AsNoTracking()
            .OrderBy(c => c.FullName)
            .ToListAsync();

        return View(clients);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = await _context.Clients
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client == null)
        {
            return NotFound();
        }

        return View(client);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        string fullName,
        string? phone,
        string? address)
    {
        var client = await _context.Clients
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(fullName)
            || fullName.Length > 150)
        {
            ModelState.AddModelError(
                "FullName",
                "Введите ФИО длиной до 150 символов.");
        }

        if (!string.IsNullOrWhiteSpace(phone)
            && (phone.Length > 20 ||
                !new System.ComponentModel.DataAnnotations
                    .PhoneAttribute().IsValid(phone)))
        {
            ModelState.AddModelError(
                "Phone",
                "Введите корректный номер телефона.");
        }

        if (address != null && address.Length > 250)
        {
            ModelState.AddModelError(
                "Address",
                "Адрес не должен превышать 250 символов.");
        }

        client.FullName = fullName?.Trim() ?? "";
        client.Phone = string.IsNullOrWhiteSpace(phone)
            ? null : phone.Trim();
        client.Address = string.IsNullOrWhiteSpace(address)
            ? null : address.Trim();

        if (!ModelState.IsValid)
        {
            return View(client);
        }

        if (client.User.PhoneNumber != client.Phone)
        {
            client.User.PhoneNumber = client.Phone;
            client.User.PhoneNumberConfirmed = false;
        }

        await _context.SaveChangesAsync();

        TempData["Success"] =
            "Данные клиента успешно обновлены.";

        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
    int id,
    [FromServices] UserManager<IdentityUser> userManager)
    {
        var client = await _context.Clients
            .Include(c => c.User)
            .Include(c => c.Orders)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client == null)
        {
            return NotFound();
        }

        if (client.Orders.Any())
        {
            TempData["Error"] =
                "Нельзя удалить клиента, у которого есть рекламные заказы.";

            return RedirectToAction(nameof(Index));
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var user = client.User;

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();

            var result = await userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "Не удалось удалить учётную запись клиента.";

                return RedirectToAction(nameof(Index));
            }

            await transaction.CommitAsync();

            TempData["Success"] =
                "Клиент успешно удалён.";
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();

            TempData["Error"] =
                "Произошла ошибка при удалении клиента.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ClientCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ClientCreateViewModel model,
        [FromServices] UserManager<IdentityUser> userManager)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new IdentityUser
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            PhoneNumber = model.Phone?.Trim(),
            EmailConfirmed = true
        };

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var result = await userManager.CreateAsync(
                user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty, error.Description);
                }

                await transaction.RollbackAsync();
                return View(model);
            }

            var roleResult = await userManager.AddToRoleAsync(
                user, "Client");

            if (!roleResult.Succeeded)
            {
                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty, error.Description);
                }

                await transaction.RollbackAsync();
                return View(model);
            }

            var client = new Client
            {
                UserId = user.Id,
                FullName = model.FullName.Trim(),
                Phone = model.Phone?.Trim(),
                Address = model.Address?.Trim()
            };

            _context.Clients.Add(client);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Success"] =
                "Клиент успешно создан.";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();

            ModelState.AddModelError(
                string.Empty,
                "Произошла ошибка при создании клиента.");

            return View(model);
        }
    }

}
