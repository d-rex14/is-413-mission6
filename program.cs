using Microsoft.EntityFrameworkCore;
using Mission06_DevinHolderness.Models;

var builder = WebApplication.CreateBuilder(args);

// add services to the container
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MovieContext>(options =>
    options.UseSqlite("Data Source=movies.sqlite"));

var app = builder.Build();

// configure the http request pipeline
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
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();