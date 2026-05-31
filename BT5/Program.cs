using BT5.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var books = context.Books.ToList();
        foreach (var book in books)
        {
            if (book.Title.Contains("Cuộc Sống")) book.ImageUrl = "/images/Cuộc Sống Rất Giống Cuộc Đời.jpg";
            else if (book.Title.Contains("Lập Trình")) book.ImageUrl = "/images/Lập Trình C# Cơ Bản.jpg";
            else if (book.Title.Contains("Java")) book.ImageUrl = "/images/Java Cơ Bản.jpg";
            else if (book.Title.Contains("Sống Khỏe")) book.ImageUrl = "/images/Sống Khỏe Mỗi Ngày.jpg";
        }
        context.SaveChanges();
    }
    catch (Exception)
    {
        // Ignore if database is not ready
    }
}

app.Run();