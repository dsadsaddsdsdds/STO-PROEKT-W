
using Green.Data;
using Green.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// SQLITE — настройка базы данных
// ==========================================

// Путь к папке базы данных.
// На Timeweb можно задать постоянную папку
// через переменную окружения SQLITE_DATA_DIR.
var dataDirectory = Environment.GetEnvironmentVariable("SQLITE_DATA_DIR");

if (string.IsNullOrWhiteSpace(dataDirectory))
{
    dataDirectory = Path.Combine(
        builder.Environment.ContentRootPath,
        "app_data"
    );
}

// Создаём папку ДО подключения SQLite
Directory.CreateDirectory(dataDirectory);

// Полный путь к файлу базы
var dbPath = Path.Combine(dataDirectory, "GreenGarageDb.db");
Console.WriteLine($"CONTENT ROOT: {builder.Environment.ContentRootPath}");
Console.WriteLine($"SQLITE DATA DIR: {dataDirectory}");
Console.WriteLine($"SQLITE FULL PATH: {dbPath}");
Console.WriteLine($"DIRECTORY EXISTS: {Directory.Exists(dataDirectory)}");
Console.WriteLine($"DIRECTORY WRITABLE: {CanWriteToDirectory(dataDirectory)}");
// Строка подключения
var connectionString = $"Data Source={dbPath}";

// Регистрируем EF Core
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// ==========================================
// ASP.NET IDENTITY
// ==========================================

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;

    options.Password.RequireDigit = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;

    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// ==========================================
// MVC И RAZOR PAGES
// ==========================================

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// HTTPS
builder.Services.AddHttpsRedirection(options =>
{
    options.HttpsPort = 7092;
});

// ==========================================
// СОЗДАНИЕ ПРИЛОЖЕНИЯ
// ==========================================

var app = builder.Build();
Console.WriteLine("=== APPLICATION BUILT ===");
// ==========================================
// АВТОМАТИЧЕСКИЕ МИГРАЦИИ
// ==========================================

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        var dbContext = services.GetRequiredService<ApplicationDbContext>();

        await dbContext.Database.MigrateAsync();

        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("SQLite database initialized: {DatabasePath}", dbPath);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ошибка при применении миграций БД");
        throw;
    }
}

// ==========================================
// ЗАПОЛНЕНИЕ БАЗЫ ДАННЫХ
// ==========================================

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    await DbInitializer.SeedAsync(services, builder.Configuration);
}

// ==========================================
// HTTP PIPELINE
// ==========================================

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

app.MapRazorPages();
static bool CanWriteToDirectory(string path)
{
    try
    {
        var testFile = Path.Combine(path, "write_test.tmp");
        File.WriteAllText(testFile, "test");
        File.Delete(testFile);
        return true;
    }
    catch
    {
        return false;
    }
}
Console.WriteLine("=== APPLICATION STARTING ===");
app.Run();
