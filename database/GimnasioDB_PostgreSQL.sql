-- =============================================
-- Base de datos en la nube (Neon - PostgreSQL)  SEMANA15
-- Misma estructura y datos que GimnasioDB.sql (SQL Server), adaptada a PostgreSQL:
--   IDENTITY(1,1)  -> GENERATED ALWAYS AS IDENTITY
--   NVARCHAR       -> VARCHAR (PostgreSQL ya guarda texto en UTF-8)
--   BIT            -> BOOLEAN
--   DATETIME2      -> TIMESTAMPTZ   / SYSUTCDATETIME() -> NOW()
--   [Plan]         -> "Plan" (EF Core usa los nombres entre comillas dobles)
-- Ejecutar en el SQL Editor de Neon sobre la base neondb.
-- =============================================
DROP TABLE IF EXISTS "Usuario";
DROP TABLE IF EXISTS "Socio";
DROP TABLE IF EXISTS "Plan";

CREATE TABLE "Plan" (
    "PlanId"        INT GENERATED ALWAYS AS IDENTITY CONSTRAINT "PK_Plan" PRIMARY KEY,
    "Nombre"        VARCHAR(50)   NOT NULL CONSTRAINT "UQ_Plan_Nombre" UNIQUE,
    "Descripcion"   VARCHAR(200)  NULL,
    "PrecioMensual" DECIMAL(10,2) NOT NULL,
    "DuracionMeses" INT           NOT NULL,
    "Activo"        BOOLEAN       NOT NULL
);

CREATE TABLE "Socio" (
    "SocioId"          INT GENERATED ALWAYS AS IDENTITY CONSTRAINT "PK_Socio" PRIMARY KEY,
    "Nombres"          VARCHAR(60)  NOT NULL,
    "Apellidos"        VARCHAR(60)  NOT NULL,
    "Dni"              CHAR(8)      NOT NULL CONSTRAINT "UQ_Socio_Dni" UNIQUE,
    "Email"            VARCHAR(100) NULL,
    "FechaInscripcion" DATE         NOT NULL,
    "Activo"           BOOLEAN      NOT NULL,
    "PlanId"           INT          NOT NULL
        CONSTRAINT "FK_Socio_Plan" REFERENCES "Plan"("PlanId")
);

INSERT INTO "Plan" ("Nombre", "Descripcion", "PrecioMensual", "DuracionMeses", "Activo") VALUES
('Básico',     'Acceso a sala de máquinas en horario regular',   79.90,  1, TRUE),
('Premium',    'Sala de máquinas + clases grupales',            129.90,  3, TRUE),
('Black',      'Acceso total 24/7, clases y nutricionista',     199.90, 12, TRUE),
('Estudiante', 'Plan antiguo con descuento (ya no se vende)',    59.90,  1, FALSE);

INSERT INTO "Socio" ("Nombres", "Apellidos", "Dni", "Email", "FechaInscripcion", "Activo", "PlanId") VALUES
('Lucía',   'Ramírez Torres', '71234567', 'lucia.ramirez@gmail.com',   '2026-08-01', TRUE,  1),
('Diego',   'Huamán Quispe',  '72345678', 'diego.huaman@gmail.com',    '2026-08-15', TRUE,  2),
('Valeria', 'Paredes Soto',   '73456789', 'valeria.paredes@gmail.com', '2026-09-03', TRUE,  2),
('Andrés',  'Castillo Rojas', '74567890', NULL,                        '2026-09-20', FALSE, 1),
('Camila',  'Flores Medina',  '75678901', 'camila.flores@gmail.com',   '2026-10-05', TRUE,  3),
('Joaquín', 'Vargas León',    '76789012', 'joaquin.vargas@gmail.com',  '2026-10-28', TRUE,  3);

CREATE TABLE "Usuario" (
    "UsuarioId"     INT GENERATED ALWAYS AS IDENTITY CONSTRAINT "PK_Usuario" PRIMARY KEY,
    "Correo"        VARCHAR(100) NOT NULL CONSTRAINT "UQ_Usuario_Correo" UNIQUE,
    "ClaveHash"     VARCHAR(100) NOT NULL,
    "Rol"           VARCHAR(20)  NOT NULL
        CONSTRAINT "CK_Usuario_Rol" CHECK ("Rol" IN ('Recepcionista', 'Gerente')),
    "FechaRegistro" TIMESTAMPTZ  NOT NULL
);

-- Usuarios de prueba (mismas claves que en SQL Server):
--   gerente@gimnasio.pe   -> Gerente2026*
--   recepcion@gimnasio.pe -> Recepcion2026*
INSERT INTO "Usuario" ("Correo", "ClaveHash", "Rol", "FechaRegistro") VALUES
('gerente@gimnasio.pe',   '$2a$11$0yqCl4f/1J6FfkjsoCokROOcvEdKHrswO7gNnHCsYU9IIY1rFLweq', 'Gerente',       NOW()),
('recepcion@gimnasio.pe', '$2a$11$HOjTme6xkaM6hshfNPa.l.yB8EamNM5W51BGFPpY74btG9cw4LylG', 'Recepcionista', NOW());

SELECT * FROM "Plan";
SELECT * FROM "Socio";
SELECT "UsuarioId", "Correo", "Rol" FROM "Usuario";
