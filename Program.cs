using Microsoft.EntityFrameworkCore;
using StudentApp.Data;
using StudentApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAvatarStorageService, AvatarStorageService>();

var app = builder.Build();

// Миграцияларды қолдану және бастапқы деректерді қосу (тек дерекқор бос болса)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

// uploads бумасынан тек сурет файлдары беріледі: .php, .js, .html, .exe т.б. 404 қайтарады
var allowedUploadExtensions = new[] { ".jpg", ".jpeg", ".png" };
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? string.Empty;
    if (path.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
    {
        var extension = Path.GetExtension(path);
        if (!allowedUploadExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    }

    await next();
});

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Students}/{action=Index}/{id?}");

app.Run();
