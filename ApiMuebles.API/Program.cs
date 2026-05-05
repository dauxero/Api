using ApiMuebles.Application.Interfaces;
using ApiMuebles.Application.Repositories;
using ApiMuebles.Application.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IFurnitureRepository, InMemoryFurnitureRepository>();
builder.Services.AddScoped<IFurnitureService, FurnitureService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
