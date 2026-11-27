# Gimnasio — SEMANA15: Microservicios con API Gateway (Ocelot)

> Base: API en capas con DTOs, AutoMapper y JWT de las SEMANAS 13 y 14.

Web API REST en capas con **ASP.NET Core (.NET 10)**, **Entity Framework Core 10** (base de datos primero) y **AutoMapper**.

**Tema:** gestión de un gimnasio. Un **Plan** de membresía (Básico, Premium, Black…) tiene muchos **Socios** (relación 1:N).

## Arquitectura
| Proyecto | Contenido |
|---|---|
| `Gimnasio.Entidades` | Entidades (`Plan`, `Socio`) generadas con Scaffold y DTOs |
| `Gimnasio.Datos` | `GimnasioContext` y repositorios (`IPlanRepository`, `ISocioRepository`) |
| `Gimnasio.Negocio` | Servicios, reglas de negocio, `ReglaNegocioException` y `MappingProfile` |
| `Gimnasio.Api` | Controladores (`PlanesController`, `SociosController`) y `Program.cs` |

Referencias: `Api → Negocio → Datos → Entidades`.

## Reglas de negocio (409 Conflict)
1. No pueden existir dos planes con el mismo nombre.
2. No se puede eliminar un plan que tiene socios inscritos.
3. El DNI de un socio no se puede repetir.
4. Solo se puede inscribir a un socio en un plan existente y activo.

## Endpoints
| Método | Ruta |
|---|---|
| GET | `/api/planes` |
| GET | `/api/planes/{id}` |
| GET | `/api/planes/{id}/socios` (ruta anidada) |
| POST | `/api/planes` |
| PUT | `/api/planes/{id}` |
| DELETE | `/api/planes/{id}` |
| GET | `/api/socios?planId=&nombre=&activo=` (filtros) |
| GET | `/api/socios/{id}` |
| POST | `/api/socios` |
| PUT | `/api/socios/{id}` |
| DELETE | `/api/socios/{id}` |

## Cómo ejecutar
1. Ejecutar `database/GimnasioDB.sql` en SQL Server.
2. Guardar la cadena de conexión en User Secrets (no está en el repositorio):
   ```
   dotnet user-secrets set "ConnectionStrings:GimnasioDB" "Server=(localdb)\MSSQLLocalDB;Database=GimnasioDB;Trusted_Connection=True;TrustServerCertificate=True" --project Gimnasio.Api
   ```
3. `dotnet run --project Gimnasio.Api` y abrir `http://localhost:5080/swagger`.

## SEMANA14: autenticación JWT y roles

Roles propios del gimnasio (los asigna el servidor, nunca el cliente):
- **Recepcionista**: registra y actualiza socios, consulta planes y socios. Toda cuenta nueva nace con este rol.
- **Gerente**: además crea, edita y elimina planes, y es el único que puede eliminar socios.

| Endpoint | Sin token | Recepcionista | Gerente |
|---|---|---|---|
| POST /api/auth/registro, POST /api/auth/login | Sí | Sí | Sí |
| GET /api/planes, GET /api/planes/{id} | Sí | Sí | Sí |
| GET /api/auth/perfil | No (401) | Sí | Sí |
| GET /api/socios, GET /api/socios/{id}, GET /api/planes/{id}/socios | No (401) | Sí | Sí |
| POST /api/socios, PUT /api/socios/{id} | No (401) | Sí | Sí |
| POST, PUT, DELETE /api/planes | No (401) | No (403) | Sí |
| DELETE /api/socios/{id} | No (401) | No (403) | Sí |

Configuración: la sección `Jwt` (emisor, audiencia, minutos) está en `appsettings.json`.
La clave secreta **no** está en el repositorio; se configura con User Secrets:
```
dotnet user-secrets set "Jwt:Clave" "<clave de al menos 32 caracteres>" --project Gimnasio.Api
```
Usuarios de prueba del script SQL: `gerente@gimnasio.pe` (Gerente2026*) y `recepcion@gimnasio.pe` (Recepcion2026*).


## SEMANA15: microservicios con API Gateway (Ocelot)

| Proyecto | Rol | Puerto local |
|---|---|---|
| `GatewayApi` | API Gateway con **Ocelot 25** y validación JWT. Único punto de entrada | `5000` |
| `Gimnasio.Api` | Microservicio 1: API de la S14 (planes, socios, auth) | `5080` |
| `Gimnasio.Entrenadores` | Microservicio 2: entrenadores del gimnasio (datos en memoria, exige JWT) | `5081` |

### Tabla de rutas
| Upstream (cliente → gateway) | Método | Downstream (gateway → servicio) | Token |
|---|---|---|---|
| `/gateway/auth/{everything}` | POST | `Gimnasio.Api /api/auth/{everything}` | No |
| `/gateway/auth/perfil` | GET | `Gimnasio.Api /api/auth/perfil` | Sí |
| `/gateway/planes{everything}` | GET | `Gimnasio.Api /api/planes{everything}` | No |
| `/gateway/planes{everything}` | POST, PUT, DELETE | `Gimnasio.Api /api/planes{everything}` | Sí |
| `/gateway/socios{everything}` | GET | `Gimnasio.Api /api/socios{everything}` | No (la API exige token) |
| `/gateway/socios{everything}` | POST, PUT, DELETE | `Gimnasio.Api /api/socios{everything}` | Sí |
| `/gateway/entrenadores{everything}` | GET | `Gimnasio.Entrenadores /api/entrenadores{everything}` | Sí |

- `GatewayApi/ocelot.json`: rutas hacia `localhost` (desarrollo).
- `GatewayApi/ocelot.Production.json`: rutas hacia los hosts públicos de Render (`https`, puerto 443).

### Ejecutar en local (3 terminales)
```
dotnet user-secrets set "Jwt:Clave" "<la misma clave de la S14>" --project GatewayApi
dotnet user-secrets set "Jwt:Clave" "<la misma clave de la S14>" --project Gimnasio.Entrenadores
dotnet run --project Gimnasio.Api
dotnet run --project Gimnasio.Entrenadores
dotnet run --project GatewayApi
```
Pruebas: `pruebas.http` (todas por `http://localhost:5000`).

### Nube
- Hosting: **Render** (plan gratuito, Docker). Cada proyecto tiene su `Dockerfile` (contexto: raíz del repo).
- Base de datos: **Neon** (PostgreSQL gratuito). Script: `database/GimnasioDB_PostgreSQL.sql`.
- Variables de entorno (no están en el repositorio):
  - Los tres servicios: `Jwt__Clave` (la misma clave).
  - `Gimnasio.Api`: `ConnectionStrings__GimnasioDB` y `BaseDatos__Proveedor=PostgreSQL`.
