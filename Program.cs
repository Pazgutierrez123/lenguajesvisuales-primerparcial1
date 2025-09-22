using CitasMedicas.Data;
using CitasMedicas.Middleware;
using CitasMedicas.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization; // ✅ Opción A: IgnoreCycles

var builder = WebApplication.CreateBuilder(args);

// -------------------------
// EF Core + SQL Server
// -------------------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// -------------------------
// Controllers + JSON (Opción A: ignorar ciclos globalmente)
// -------------------------
builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        // ✅ Propiedades correctas en JsonSerializerOptions
        o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// -------------------------
// Servicios
// -------------------------
builder.Services.AddScoped<IJwtService, JwtService>();

// -------------------------
// Validación de clave JWT (mín. 32 bytes / 256 bits)
// -------------------------
var keyString = builder.Configuration["Jwt:Key"]!;
if (Encoding.UTF8.GetBytes(keyString).Length < 32)
    throw new InvalidOperationException("JWT Key must be at least 32 bytes (256 bits) for HS256.");

// -------------------------
// Autenticación JWT
// -------------------------
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString))
        };
    });

// -------------------------
// Swagger + esquema Bearer (con Reference = "Bearer")
// -------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "CitasMedicas API", Version = "v1" });

    var bearer = new OpenApiSecurityScheme
    {
        Description = "Autorización JWT. Ejemplo: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };

    c.AddSecurityDefinition("Bearer", bearer);

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// -------------------------
// Middleware global de errores
// -------------------------
app.UseMiddleware<ErrorHandlerMiddleware>();

// -------------------------
// Migraciones + datos seed
// -------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();         // aplica migraciones pendientes
    await DbSeeder.SeedAsync(db);  // carga datos iniciales si faltan
}

// -------------------------
// Pipeline HTTP
// -------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();  // primero autenticación
app.UseAuthorization();   // luego autorización

app.MapControllers();

app.Run();
