using BeFit.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Data
{
    // Dodaje rolę Admin, konto administratora i jedno ćwiczenie testowe
    public static class DbSeeder
    {
        public const string AdminRole = "Admin";
        public const string AdminEmail = "admin@befit.pl";
        public const string AdminPassword = "Admin123!";

        public static async Task SeedAsync(IServiceProvider services)
        {
            var db = services.GetRequiredService<ApplicationDbContext>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            if (!await roleManager.RoleExistsAsync(AdminRole))
            {
                await roleManager.CreateAsync(new IdentityRole(AdminRole));
            }

            var admin = await userManager.FindByEmailAsync(AdminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser();
                admin.UserName = AdminEmail;
                admin.Email = AdminEmail;
                await userManager.CreateAsync(admin, AdminPassword);
            }
            if (!await userManager.IsInRoleAsync(admin, AdminRole))
            {
                await userManager.AddToRoleAsync(admin, AdminRole);
            }

            if (!await db.ExerciseTypes.AnyAsync())
            {
                db.ExerciseTypes.Add(new ExerciseType { Name = "Przysiad ze sztangą" });
                await db.SaveChangesAsync();
            }
        }
    }
}
