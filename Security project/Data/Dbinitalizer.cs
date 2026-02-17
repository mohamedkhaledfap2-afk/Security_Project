using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Security_project.Model.Entities;

namespace Security_project.Data
{
    public class Dbinitalizer
    {
        public static async Task InitializeAsync(AppDbContext context
            , UserManager<Appuser> appuser, RoleManager<IdentityRole> roleManager)
        {
            context.Database.EnsureCreated();
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }
            await context.SaveChangesAsync();
            if (!await roleManager.RoleExistsAsync("User"))
            {
                await roleManager.CreateAsync(new IdentityRole("User"));
            }

            var adminuser = new Appuser
            {
                UserName = "admin",
                Email = "lll@exaple.com"
            };
            var result = await appuser.CreateAsync(adminuser , "Admin@123");
            if (result.Succeeded)
            {
                await appuser.AddToRoleAsync(adminuser, "Admin");
            }
        }
    } 
}
