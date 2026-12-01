using Microsoft.AspNetCore.Identity;
using UserRoles.Models;

namespace UserRoles.Services;

public static class SeedService
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<Users>>();
        foreach (var role in new[] { "Admin", "User" })
            if (!await roleManager.RoleExistsAsync(role)) await roleManager.CreateAsync(new IdentityRole(role));

        const string email = "admin@codehub.com";
        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new Users { UserName = email, Email = email, FullName = "Code Hub", EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, "Admin@123456");
            if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
        if (!await userManager.IsInRoleAsync(admin, "Admin")) await userManager.AddToRoleAsync(admin, "Admin");
    }
}
