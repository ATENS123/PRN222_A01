using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using SmartTravelSystem.Models;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register the scaffolded DbContext so it can be injected into controllers
builder.Services.AddDbContext<DbtravelCenterContext>(options =>
    options.UseSqlServer("Server=LAPTOP-15HFC66S\\SQLEXPRESS;Database=DBTravelCenter;Trusted_Connection=true;TrustServerCertificate=true;"));

// Session for simple login state
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
