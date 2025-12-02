using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Taller_ASP.NET_Core.Models;

namespace Taller_ASP.NET_Core.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(ApplicationDbContext context, 
            UserManager<IdentityUser> userManager, 
            RoleManager<IdentityRole> roleManager)
        {
            await context.Database.EnsureCreatedAsync();

            string[] roleNames = { "Administrador", "Usuario" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                    await roleManager.CreateAsync(new IdentityRole(roleName));
            }

            var adminEmail = "admin@biblioteca.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(adminUser, "Admin123!");
                await userManager.AddToRoleAsync(adminUser, "Administrador");
            }

            var testEmail = "usuario@ejemplo.com";
            var testUser = await userManager.FindByEmailAsync(testEmail);
            if (testUser == null)
            {
                testUser = new IdentityUser
                {
                    UserName = testEmail,
                    Email = testEmail,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(testUser, "Usuario123!");
                await userManager.AddToRoleAsync(testUser, "Usuario");
            }

            if (!context.Books.Any())
            {
                var books = new[]
                {
                    new Book { Title = "Cien Años de Soledad", Author = "Gabriel García Márquez", 
                        ISBN = "9780307474728", Category = "Ficción", PublicationYear = 1967,
                        Description = "Una obra maestra de la literatura latinoamericana.",
                        Status = BookStatus.Available, AddedByUserId = adminUser.Id,
                        CreatedAt = DateTime.Now.AddDays(-30) },
                    
                    new Book { Title = "El Quijote", Author = "Miguel de Cervantes", 
                        ISBN = "9788467034261", Category = "Clásicos", PublicationYear = 1605,
                        Description = "La obra más importante de la literatura española.",
                        Status = BookStatus.Available, AddedByUserId = adminUser.Id,
                        CreatedAt = DateTime.Now.AddDays(-25) },
                    
                    new Book { Title = "Introducción a la Programación", Author = "John Smith", 
                        ISBN = "9780131103627", Category = "Tecnología", PublicationYear = 2022,
                        Description = "Fundamentos de programación para principiantes.",
                        Status = BookStatus.Borrowed, AddedByUserId = adminUser.Id,
                        CreatedAt = DateTime.Now.AddDays(-20) },
                    
                    new Book { Title = "Historia del Arte", Author = "E.H. Gombrich", 
                        ISBN = "9780714832470", Category = "Arte", PublicationYear = 1950,
                        Description = "Una introducción accesible al arte occidental.",
                        Status = BookStatus.Available, AddedByUserId = adminUser.Id,
                        CreatedAt = DateTime.Now.AddDays(-15) }
                };

                await context.Books.AddRangeAsync(books);
                await context.SaveChangesAsync();
            }
        }
    }
}