using Microsoft.EntityFrameworkCore;
using PlatformService.Data;
using PlatFormService.Data;

var builder = WebApplication.CreateBuilder(args);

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

app.Run();
