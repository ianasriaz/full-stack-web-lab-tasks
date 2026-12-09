using Ecommerce.Application.Abstractions;
using Ecommerce.Domain;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAdminAsync(
        EcommerceDbContext dbContext,
        IPasswordHasher passwordHasher,
        CancellationToken cancellationToken = default)
    {
        const string adminEmail = "admin@ecommerce.local";
        if (await dbContext.Users.AnyAsync(user => user.Email == adminEmail, cancellationToken))
        {
            return;
        }

        var admin = new User
        {
            FullName = "Store Administrator",
            Email = adminEmail,
            PasswordHash = passwordHasher.Hash("Admin123!"),
            Role = "Admin",
            CreatedUtc = DateTime.UtcNow
        };

        dbContext.Users.Add(admin);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
