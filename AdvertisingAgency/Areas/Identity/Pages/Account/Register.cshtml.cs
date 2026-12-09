
using System.ComponentModel.DataAnnotations;
using AdvertisingAgency.Data;
using AdvertisingAgency.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AdvertisingAgency.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RegisterModel> _logger;

        public RegisterModel(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ApplicationDbContext context,
            ILogger<RegisterModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Введите ФИО.")]
            [StringLength(150)]
            [Display(Name = "ФИО")]
            public string FullName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Введите электронную почту.")]
            [EmailAddress(ErrorMessage = "Некорректный адрес электронной почты.")]
            [StringLength(256)]
            [Display(Name = "Электронная почта")]
            public string Email { get; set; } = string.Empty;

            [Phone(ErrorMessage = "Некорректный номер телефона.")]
            [StringLength(20)]
            [Display(Name = "Номер телефона")]
            public string? Phone { get; set; }

            [StringLength(250)]
            [Display(Name = "Адрес")]
            public string? Address { get; set; }

            [Required(ErrorMessage = "Введите пароль.")]
            [StringLength(100, MinimumLength = 6,
                ErrorMessage = "Пароль должен содержать от 6 до 100 символов.")]
            [DataType(DataType.Password)]
            [Display(Name = "Пароль")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "Подтвердите пароль.")]
            [DataType(DataType.Password)]
            [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают.")]
            [Display(Name = "Подтверждение пароля")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public IActionResult OnGet(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return LocalRedirect("~/");
            }

            ReturnUrl = returnUrl;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return LocalRedirect("~/");
            }

            ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = new IdentityUser
            {
                UserName = Input.Email.Trim(),
                Email = Input.Email.Trim(),
                PhoneNumber = Input.Phone?.Trim(),
                EmailConfirmed = true
            };

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var createResult =
                    await _userManager.CreateAsync(user, Input.Password);

                if (!createResult.Succeeded)
                {
                    foreach (var error in createResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }

                    await transaction.RollbackAsync();
                    return Page();
                }

                var roleResult =
                    await _userManager.AddToRoleAsync(user, "Client");

                if (!roleResult.Succeeded)
                {
                    foreach (var error in roleResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }

                    await transaction.RollbackAsync();
                    return Page();
                }

                var client = new Client
                {
                    UserId = user.Id,
                    FullName = Input.FullName.Trim(),
                    Phone = Input.Phone?.Trim(),
                    Address = Input.Address?.Trim()
                };

                _context.Clients.Add(client);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                _logger.LogError(ex, "Ошибка регистрации клиента.");

                ModelState.AddModelError(
                    string.Empty,
                    "Не удалось зарегистрировать клиента. Попробуйте ещё раз.");

                return Page();
            }

            _logger.LogInformation("Зарегистрирован новый клиент.");

            await _signInManager.SignInAsync(user, isPersistent: false);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return LocalRedirect("~/");
        }
    }
}
