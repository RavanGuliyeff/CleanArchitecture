using Microsoft.AspNetCore.Identity;
using Peerstack.Domain.Constants;

namespace Peerstack.Persistence.Seeders;

public class RoleSeeder
{
    public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
    {
        var roles = new[]
        {
            Roles.SuperAdmin,
            Roles.Admin,
            Roles.Moderator,
            Roles.Student
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
}
