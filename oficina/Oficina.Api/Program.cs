using Microsoft.EntityFrameworkCore;
using Oficina.Api.Data;
using Oficina.Core;

var builder = WebApplication.CreateBuilder(args);

// Provider dinâmico
builder.Services.AddDbContext<OficinaContext>(opt =>
{
    var prov = builder.Configuration["DbProvider"]?.ToLowerInvariant();
    if (prov == "oracle")
        opt.UseOracle(builder.Configuration.GetConnectionString("Oracle"));
    else
        opt.UseSqlite(builder.Configuration.GetConnectionString("Sqlite"));
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger(); app.UseSwaggerUI();
app.MapControllers();

// Seed simples (funciona com SQLite)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OficinaContext>();
    db.Database.EnsureCreated();

    if (!db.Set<Usuario>().Any())
        db.Set<Usuario>().Add(new Usuario { Username = "admin", PasswordHash = BCrypt.Net.BCrypt.HashPassword("123") });

    if (!db.Set<Cliente>().Any())
        db.Set<Cliente>().Add(new Cliente { Nome = "Cliente Teste", CpfCnpj = "00000000000" });

    db.SaveChanges();
}

app.Run();
