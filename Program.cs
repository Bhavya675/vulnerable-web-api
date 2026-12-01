using Microsoft.EntityFrameworkCore;
using VulnerableWebApi.Models;
using VulnerableWebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Issue: Overly permissive CORS policy combined with AllowCredentials (or wildcard origin)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Issue: Hardcoded connection string fallback in Program.cs
var connStr = builder.Configuration.GetConnectionString("DefaultConnection")
              ?? "Server=prod-db.internal;Database=AppDb;User Id=sa;Password=P@ssw0rd123!;TrustServerCertificate=True;";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connStr));

// Issue: Captive dependency - Singleton injecting Scoped service (UserService)
builder.Services.AddScoped<UserService>();
builder.Services.AddSingleton<AuditBackgroundLogger>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Issue: Swagger exposed unconditionally in Production without auth
app.UseSwagger();
app.UseSwaggerUI();

// Issue: Detailed exception page exposed unconditionally in Production
app.UseDeveloperExceptionPage();

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
this is an invalid statement;