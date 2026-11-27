namespace Gimnasio.Entrenadores.Modelos;

// Microservicio 2: entrenadores del gimnasio (datos en memoria, sin base de datos).
// No comparte clases con Gimnasio.Api: tiene su propio modelo.
public record Entrenador(
    int EntrenadorId,
    string Nombres,
    string Apellidos,
    string Especialidad,
    string Turno,
    int AniosExperiencia,
    bool Disponible);
