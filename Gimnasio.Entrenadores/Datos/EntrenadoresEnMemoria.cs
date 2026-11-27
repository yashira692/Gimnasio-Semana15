using Gimnasio.Entrenadores.Modelos;

namespace Gimnasio.Entrenadores.Datos;

// Datos en memoria (no hay base de datos en este microservicio)
public static class EntrenadoresEnMemoria
{
    public static readonly IReadOnlyList<Entrenador> Lista =
    [
        new(1, "Carlos",   "Mendoza Ruiz",    "Musculación",        "Mañana", 8, true),
        new(2, "Fiorella", "Salazar Ponce",   "Crossfit",           "Tarde",  5, true),
        new(3, "Renzo",    "Gutiérrez Vega",  "Spinning",           "Noche",  3, true),
        new(4, "Daniela",  "Ccori Mamani",    "Yoga y estiramiento","Mañana", 6, false),
        new(5, "Martín",   "Quispe Lazo",     "Funcional",          "Tarde",  4, true),
        new(6, "Ximena",   "Torres Aguilar",  "Nutrición deportiva","Noche",  7, true)
    ];
}
