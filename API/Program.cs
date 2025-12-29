using API.Middlewares;
using Application.Interfaces;
using Application.Services;
using Domain.Interfaces;
using Infrastructure.Configurations;
using Infrastructure.Extensions;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql( builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IShortUrlRepository, ShortUrlRepository>();
builder.Services.AddRedis(builder.Configuration.GetConnectionString("Redis"));
builder.Services.Configure<HostOption>(
    builder.Configuration.GetSection("Host"));
builder.Services.AddScoped<IShortUrlService, ShortUrlService>();

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseRouting();
app.MapControllers();

app.Run();
