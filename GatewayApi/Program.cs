using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 1) Tabla de rutas de Ocelot.
//    En local: ocelot.json (localhost). En la nube (Production): ocelot.Production.json (hosts públicos de Render).
var archivoOcelot = builder.Environment.IsProduction() ? "ocelot.Production.json" : "ocelot.json";
builder.Configuration.AddJsonFile(archivoOcelot, optional: false, reloadOnChange: true);

// 2) El gateway valida el JWT antes de reenviar (esquema "Bearer").
//    Misma clave, emisor y audiencia que Gimnasio.Api; la clave va en User Secrets o en Jwt__Clave.
var emisor = builder.Configuration["Jwt:Emisor"];
var audiencia = builder.Configuration["Jwt:Audiencia"];
var clave = builder.Configuration["Jwt:Clave"];
if (string.IsNullOrWhiteSpace(clave) || clave.Length < 32)
    throw new InvalidOperationException("Jwt:Clave debe tener al menos 32 caracteres (User Secrets o variable Jwt__Clave).");

builder.Services
    .AddAuthentication()
    .AddJwtBearer("Bearer", options =>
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
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave))
        };
    });

// 3) CORS: permite probar el gateway desde una página web (cliente del navegador)
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// 4) Ocelot
builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

app.UseCors();

// Cliente web de pruebas (wwwroot/pruebas.html): llama solo al gateway
app.UseStaticFiles();

// Página simple en la raíz para comprobar que el gateway está publicado (Ocelot solo atiende /gateway/...)
app.MapWhen(ctx => ctx.Request.Path == "/" || ctx.Request.Path == "/health", raiz =>
    raiz.Run(async ctx =>
    {
        ctx.Response.ContentType = "application/json; charset=utf-8";
        await ctx.Response.WriteAsync("{\"servicio\":\"GatewayApi\",\"estado\":\"ok\",\"rutas\":\"/gateway/...\"}");
    }));

await app.UseOcelot();

app.Run();
