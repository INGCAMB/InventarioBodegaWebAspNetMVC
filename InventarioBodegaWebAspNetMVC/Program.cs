using BCrypt.Net;
using InventarioBodegaWebAspNetMVC.Data;
using InventarioBodegaWebAspNetMVC.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Agregar MySQL
builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("CadenaSQL"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("CadenaSQL"))
    )
);

// Add services to the container. MVC
builder.Services.AddControllersWithViews();

// Autenticación con cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDBContext>();
    context.Database.Migrate(); // Aplica migraciones si no existen

    // Crear admin inicial si no hay usuarios
    if (!context.Usuarios.Any())
    {
        var admin = new Usuario
        {
            Nombre = "Administrador",
            Email = "admin@bodega.com",
            Rol = "Admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!") //Cambiar después
        };
        context.Usuarios.Add(admin);
        context.SaveChanges();
    }
}


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
