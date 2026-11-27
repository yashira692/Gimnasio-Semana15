using System.Text;
using Gimnasio.Entrenadores.Datos;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// JWT: misma clave, emisor y audiencia que Gimnasio.Api (SEMANA14).
// Emisor y audiencia en appsettings.json; la clave en User Secrets o en la variable de entorno Jwt__Clave.
var emisor = builder.Configuration["Jwt:Emisor"];
var audiencia = builder.Configuration["Jwt:Audiencia"];
var clave = builder.Configuration["Jwt:Clave"];
if (string.IsNullOrWhiteSpace(clave) || clave.Length < 32)
    throw new InvalidOperationException("Jwt:Clave debe tener al menos 32 caracteres (User Secrets o variable Jwt__Clave).");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = emisor,
            ValidateAudience = true,
            ValidAudience = audiencia,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)),
            NameClaimType = "email",
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();

// CORS: permite llamar directo al servicio desde una página web de pruebas
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping);

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// Todos los endpoints de entrenadores exigen token (cualquier rol autenticado)
var entrenadores = app.MapGroup("/api/entrenadores").RequireAuthorization();

// GET /api/entrenadores?especialidad=&disponible=   (lista con filtros opcionales)
entrenadores.MapGet("/", (string? especialidad, bool? disponible) =>
{
    var query = EntrenadoresEnMemoria.Lista.AsEnumerable();
    if (!string.IsNullOrWhiteSpace(especialidad))
        query = query.Where(e => e.Especialidad.Contains(especialidad, StringComparison.OrdinalIgnoreCase));
    if (disponible is not null)
        query = query.Where(e => e.Disponible == disponible);
    return Results.Ok(query.ToList());
});

// GET /api/entrenadores/{id}
entrenadores.MapGet("/{id:int}", (int id) =>
{
    var entrenador = EntrenadoresEnMemoria.Lista.FirstOrDefault(e => e.EntrenadorId == id);
    return entrenador is null
        ? Results.NotFound(new { mensaje = $"No existe el entrenador con id {id}." })
        : Results.Ok(entrenador);
});

// GET /api/entrenadores/turno/{turno}   (Mañana, Tarde o Noche)
entrenadores.MapGet("/turno/{turno}", (string turno) =>
    Results.Ok(EntrenadoresEnMemoria.Lista
        .Where(e => e.Turno.Equals(turno, StringComparison.OrdinalIgnoreCase))
        .ToList()));

// Público: para comprobar que el servicio está vivo (lo usa Render)
app.MapGet("/health", () => Results.Ok(new { servicio = "Gimnasio.Entrenadores", estado = "ok" }));

app.Run();
