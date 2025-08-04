using Aplication.Interfaces.ICliente;
using Aplication.Interfaces.IUsuario;
using Aplication.Services;
using Infrastructure.Command;
using Infrastructure.Data;
using Infrastructure.Query;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

//1. Configuracion basica
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Ejemplo API",
        Version = "v1",
        Description = "API de ejemplo para demostrar la arquitectura limpia con .NET 8"
    });
});

//2. Configuración de base de datos
builder.Services.AddDbContext<EjemploDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection")))
        .EnableSensitiveDataLogging());

//3. Inyecciones
builder.Services.AddScoped<IClienteCommand, ClienteCommand>();
builder.Services.AddScoped<IClienteQuery, ClienteQuery>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IUsuarioCommand, UsuarioCommand>();
builder.Services.AddScoped<IUsuarioQuery, UsuarioQuery>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

// 1.Configurá la política de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy
            .WithOrigins("http://127.0.0.1:5500") // dirección del frontend
            .AllowAnyHeader()
            .AllowAnyMethod()
    );
});

builder.Services.AddRazorPages();

var app = builder.Build();

// 2. Activá la política
app.UseCors("AllowFrontend");

// Mostrar Swagger solo en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ejemplo API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();