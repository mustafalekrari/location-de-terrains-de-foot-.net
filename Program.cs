using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using terrain.Data;
using terrain.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.UseSqlite(connectionString);
    }
    else
    {
        options.UseSqlServer(connectionString);
    }
});

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireDigit = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddSession();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// Apply migrations and seed roles and admin user
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        await db.Database.EnsureCreatedAsync();
    }
    catch
    {
        // Ignore errors during database creation
    }

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    try
    {
        string[] roles = { "Admin", "User" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Create default admin user
        var adminUser = await userManager.FindByEmailAsync("admin@terrain.com");
        if (adminUser == null)
        {
            var admin = new ApplicationUser
            {
                UserName = "admin@terrain.com",
                Email = "admin@terrain.com",
                FirstName = "Admin",
                LastName = "User",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, "admin123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        // Add sample terrains
        if (!db.Terrains.Any())
        {
            var terrains = new[]
            {
                new terrain.Models.Terrain
                {
                    Name = "Terrain Premium Casablanca",
                    Description = "Terrain de football 11v11 avec éclairage LED, vestiaires modernes et parking",
                    Location = "Casablanca - Anfa",
                    PricePerHour = 400,
                    Capacity = 22,
                    IsActive = true
                },
                new terrain.Models.Terrain
                {
                    Name = "Terrain Futsal Marrakech",
                    Description = "Terrain futsal 5v5 couvert, climatisé, idéal pour les petits groupes",
                    Location = "Marrakech - Gueliz",
                    PricePerHour = 200,
                    Capacity = 10,
                    IsActive = true
                },
                new terrain.Models.Terrain
                {
                    Name = "Terrain 7v7 Fès",
                    Description = "Terrain 7v7 en herbe synthétique, éclairage, vestiaires",
                    Location = "Fès - Nouvelle Ville",
                    PricePerHour = 250,
                    Capacity = 14,
                    IsActive = true
                },
                new terrain.Models.Terrain
                {
                    Name = "Terrain 5v5 Rabat",
                    Description = "Petit terrain futsal 5v5, parfait pour les entraînements",
                    Location = "Rabat - Agdal",
                    PricePerHour = 180,
                    Capacity = 10,
                    IsActive = true
                },
                new terrain.Models.Terrain
                {
                    Name = "Terrain 11v11 Tanger",
                    Description = "Grand terrain 11v11 en herbe naturelle, vestiaires complets",
                    Location = "Tanger - Médina",
                    PricePerHour = 500,
                    Capacity = 22,
                    IsActive = true
                },
                new terrain.Models.Terrain
                {
                    Name = "Terrain Futsal Agadir",
                    Description = "Terrain futsal moderne avec équipements de qualité",
                    Location = "Agadir - Centre",
                    PricePerHour = 220,
                    Capacity = 10,
                    IsActive = true
                }
            };

            foreach (var t in terrains)
            {
                db.Terrains.Add(t);
            }
            await db.SaveChangesAsync();
        }
    }
    catch
    {
        // Ignore errors during seeding
    }
}

app.Run();

