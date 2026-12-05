using System.Text.Encodings.Web;
using System.Text.Unicode;
using PartsUnlimited.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
// Выводить кириллицу в HTML как есть, а не в виде сущностей &#x...;
builder.Services.AddSingleton(HtmlEncoder.Create(UnicodeRanges.All));
builder.Services.AddSingleton<IProductCatalog, ProductCatalog>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// Нужен для интеграционных тестов (WebApplicationFactory<Program>).
public partial class Program { }
