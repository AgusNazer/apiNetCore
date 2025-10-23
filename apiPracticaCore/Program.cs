using apiPracticaCore.Models;
using Microsoft.EntityFrameworkCore;
using apiPracticaCore.Servicios;
using DotNetEnv;

var builder = WebApplication.CreateBuilder(args);

// Cargar variables del .env
Env.Load();
// Obtener la cadena de conexión
var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION");

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddScoped<IEmpleadosService, EmpleadosService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuración de la base de datos
builder.Services.AddDbContext<EmpleadosContext>(options =>
    options.UseSqlServer(connectionString));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
