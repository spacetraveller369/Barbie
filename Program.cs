using BarbieShopApp.Data;
using BarbieShopApp.Models;
using BarbieShopApp.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
    var db = services.GetRequiredService<ApplicationDbContext>();

    db.Database.Migrate();

    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    var adminEmail = "admin@barbie.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        var newAdmin = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(newAdmin, "Barbie123!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(newAdmin, "Admin");
        }
    }

    if (!db.Products.Any())
    {
        var barbieImages = new List<string>
        {
            "https://images.unsplash.com/photo-1734034898083-ee06576f0597?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
            "https://images.unsplash.com/photo-1731875386919-fef1bf6b79f2?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
            "https://images.unsplash.com/photo-1759006728134-1090c6eace93?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
            "https://images.unsplash.com/photo-1730647297091-094977ccbbc7?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
            "https://images.unsplash.com/photo-1731073741039-4471bcafe6d6?q=80&w=688&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
            "https://images.unsplash.com/photo-1735153617249-87dcadda7e11?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
            "https://images.unsplash.com/photo-1733043075616-1c68d70944d4?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
            "https://images.unsplash.com/photo-1745209007468-9f9c1c153ad3?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
            "https://images.unsplash.com/photo-1714562644320-b60a0f1482f7?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
            "https://images.unsplash.com/photo-1751403513952-011e9e55147f?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
            "https://images.unsplash.com/photo-1730647338786-404f7ac0c936?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D",
            "https://images.unsplash.com/photo-1777062241552-147c813a2f93?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D"
        };

        var clothesImages = new List<string>
        {
            "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSe2SYGmi5CPNgTSNuK-m2C0sRUEVWxxYK_15GwXVWP3-uc2ZPg_feGKlk&s=10",
            "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTh4xZIWgtquOUw58H8sTwLyK4VUlhKM3v6rxhrwYf6-Szrv70pTIdN-pE&s=10",
            "https://bi.ua/uploaded-images/products/521962_1.jpg",
            "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTlc8dxqn9kkg7YE2_m6BqZMeWsJ7wyvjUo8iMvuKiC0DHdV0GaRxJO69UY&s=10",
            "https://content.rozetka.com.ua/goods/images/base_action/377427041.jpg",
            "https://ir.ozone.ru/s3/multimedia-1-m/c1000/7017040102.jpg"
        };

        var products = new List<Product>();

        for (int i = 1; i <= 6; i++)
        {
            products.Add(new Product
            {
                Name = $"Коллекционная кукла Barbie #{i}",
                Description = "Эксклюзивная модель в потрясающем дизайнерском аутфите с утонченными аксессуарами.",
                Price = 1200 + (i * 150),
                Category = "Куклы",
                ImageUrl = barbieImages[i - 1]
            });
        }

        for (int i = 1; i <= 6; i++)
        {
            products.Add(new Product
            {
                Name = $"Дизайнерский аутфит Barbie #{i}",
                Description = "Элегантный наряд из лимитированной коллекции одежды, идеально подходящий для любой современной куклы.",
                Price = 450 + (i * 80),
                Category = "Одежда",
                ImageUrl = clothesImages[i - 1]
            });
        }

        db.Products.AddRange(products);
        await db.SaveChangesAsync();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/Index");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();