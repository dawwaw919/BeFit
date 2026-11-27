using System.Globalization;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

// Liczby z kropką (np. 52.5) działają niezależnie od ustawień systemu
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));

// Identity z rolami; proste hasła, żeby łatwo zakładać konta testowe
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 4;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
}).AddEntityFrameworkStores<ApplicationDbContext>();

// Polskie komunikaty błędów wiązania modeli
builder.Services.AddControllersWithViews(options =>
{
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(x => "To pole jest wymagane.");
    options.ModelBindingMessageProvider.SetValueIsInvalidAccessor(x => "Wartość '" + x + "' jest nieprawidłowa.");
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((value, field) => "Wartość '" + value + "' jest nieprawidłowa.");
    options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(x => "Wpisz poprawną liczbę.");
});

var app = builder.Build();

// Tworzy bazę (jeśli jej nie ma) i dodaje dane początkowe
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
    await DbSeeder.SeedAsync(scope.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
