using EShop.Data;
using EShop.Filters;
using EShop.Repositories;
using EShop.Repositories.Interfaces;
using EShop.Services;
using EShop.Services.Interfaces;
using Microsoft.EntityFrameworkCore; 
using Serilog;
using Serilog.Formatting.Json;

using Serilog;
using Serilog.Formatting.Json;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    
    .WriteTo.File(
        new JsonFormatter(),
        "Logs/exceptions.json",
        rollingInterval: RollingInterval.Day,
        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Error
    )
    
    .WriteTo.File(
        new JsonFormatter(),
        "Logs/requests.json",
        rollingInterval: RollingInterval.Day
    )

    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<EShopDbContext>(options =>
{
    var cs = builder.Configuration.GetConnectionString("EShopDbConnection");
    options.UseSqlServer(cs);
});
builder.Services.AddScoped<IGenreRepository, GenreRepository>();
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<LogCreateMovieFilter>();

var app = builder.Build();

app.UseMiddleware<EShop.Middleware.ExceptionMiddleware>();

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

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();