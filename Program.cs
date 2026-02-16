using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AgricultureFarmer.Areas.Identity.Data;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("AgricultureFarmerContextConnection") ?? throw new InvalidOperationException("Connection string 'AgricultureFarmerContextConnection' not found.");;

builder.Services.AddDbContext<AgricultureFarmerContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<AgricultureFarmerUser>(options => options.SignIn.RequireConfirmedAccount = false).AddEntityFrameworkStores<AgricultureFarmerContext>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();
app.UseStaticFiles();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();
app.Run();
