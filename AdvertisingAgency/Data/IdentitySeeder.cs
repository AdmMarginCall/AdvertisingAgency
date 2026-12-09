using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace AdvertisingAgency.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = serviceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        var configuration = serviceProvider
            .GetRequiredService<IConfiguration>();

        // Создаём роли
        string[] roles = { "Admin", "Manager", "Client" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!result.Succeeded)
                    throw new Exception("Не удалось создать роль: " + role);
            }
        }

        // Создаём администратора
        string adminEmail = "admin@advertisingagency.local";

        var admin = await userManager.FindByEmailAsync(adminEmail);

        if (admin == null)
        {
            string adminPassword = configuration["Admin:Password"]
                ?? throw new InvalidOperationException(
                    "Не задан пароль администратора.");

            admin = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(
                admin, adminPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join("; ",
                    result.Errors.Select(e => e.Description));

                throw new Exception(
                    "Не удалось создать администратора: " + errors);
            }
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var result = await userManager.AddToRoleAsync(admin, "Admin");

            if (!result.Succeeded)
                throw new Exception("Не удалось назначить роль Admin");
        }
    }
}