using Mapster;
using Microsoft.EntityFrameworkCore;
using PlatformService.Data;
using PlatformService.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMapster();
builder.Services.AddScoped<IPlatformRepo, PlatformRepo>();

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseInMemoryDatabase("InMemory");
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.PrepPopulation();

app.UseHttpsRedirection();

app.MapGet("v1/platform", async (IPlatformRepo repo) =>
{
    Console.WriteLine("--> Getting Platforms...");

    var platformsResult = repo.GetAllPlatforms();
    var platforms = platformsResult.Adapt<IEnumerable<PlatFormReadDTO>>();

    return Results.Ok(platforms);
});

app.Run();
