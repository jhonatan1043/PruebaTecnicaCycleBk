using Microsoft.EntityFrameworkCore;
using Infrastructure.Data;
using Api.Models;
using Microsoft.AspNetCore.Authentication;
using Application.Services;
using Infrastructure.Repositories;
using Domain.Interfaces.IServices;
using Domain.Interfaces.IRepositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularLocalhost",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

// Leer configuración de MasterKeyOptions desde appsettings / env
builder.Services.Configure<MasterKeyOptions>(builder.Configuration.GetSection("MasterKeyOptions"));

// Registrar el esquema de autenticación "MasterKey"
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "MasterKey";
    options.DefaultChallengeScheme = "MasterKey";
})
.AddScheme<AuthenticationSchemeOptions, MasterKeyAuthenticationHandler>("MasterKey", options => { });

// Política que exige autenticación por MasterKey
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireMasterKey", policy =>
    {
        policy.AddAuthenticationSchemes("MasterKey");
        policy.RequireAuthenticatedUser();
    });
});

//registrar los objetos
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("AllowAngularLocalhost");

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
