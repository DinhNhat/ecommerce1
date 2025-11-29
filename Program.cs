using Microsoft.EntityFrameworkCore;
using SportsStoreSln1.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("SportsStoreConnection") 
                       ?? throw new InvalidOperationException("Connection string 'SportsStoreConnection' not found.");
builder.Services.AddDbContext<StoreDbContext>(options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IStoreRepository, EFStoreRepository>();

var app = builder.Build();

// app.MapGet("/", () => "Hello World!");

app.UseStaticFiles();
app.MapDefaultControllerRoute();

app.Run();
