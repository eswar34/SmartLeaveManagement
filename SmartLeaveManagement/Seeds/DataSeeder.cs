using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartLeaveManagement.Data;
using SmartLeaveManagement.Models;

namespace SmartLeaveManagement.Seeds
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<AppDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // 1. Seed Roles
            string[] roles = ["Admin", "Employee"];
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
            
            if (!await context.LeaveTypes.AnyAsync())
            {
                var leaveTypes = new List<LeaveType>
                {
                    new() { Name = "Casual Leave",  MaxDaysPerYear = 12 },
                    new() { Name = "Sick Leave",    MaxDaysPerYear = 10 },
                    new() { Name = "Annual Leave",  MaxDaysPerYear = 15 },
                };
                await context.LeaveTypes.AddRangeAsync(leaveTypes);
                await context.SaveChangesAsync();
            }
            var adminEmail = "admin@smartleave.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Admin",
                    Department = "IT",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
       