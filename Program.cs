 using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PCConfiguratorAPI.Data;
using PCConfiguratorAPI.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "PC Configurator API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Введите: Bearer {ваш_токен}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new List<string>()
        }
    });
});

var connectionString = "Data Source=PCConfiguratorDB.sqlite";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

var jwtKey = builder.Configuration["Jwt:Key"] ?? "supersecretkey123456789012345678901234567890";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "PCConfigAPI";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "PCConfigClient";

 builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseStaticFiles();

 using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    
    if (!db.Components.Any())
    {
        db.Components.AddRange(
            new Component { Type = "CPU", Name = "AMD Ryzen 5 5600X", Price = 15000, Stock = 99 },
            new Component { Type = "CPU", Name = "Intel Core i5-12400F", Price = 25000, Stock = 99 },
            new Component { Type = "GPU", Name = "NVIDIA RTX 3060", Price = 30000, Stock = 99 },
            new Component { Type = "GPU", Name = "NVIDIA RTX 4070", Price = 55000, Stock = 99 },
            new Component { Type = "RAM", Name = "16GB DDR4", Price = 8000, Stock = 99 },
            new Component { Type = "RAM", Name = "32GB DDR5", Price = 15000, Stock = 99 },
            new Component { Type = "Storage", Name = "512GB SSD", Price = 5000, Stock = 99 },
            new Component { Type = "Storage", Name = "1TB SSD", Price = 8000, Stock = 99 }
        );
        await db.SaveChangesAsync();
    }
}

app.Run();
