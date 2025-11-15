public class Asistencia
{
    public DateTime Fecha { get; set; }
    public string DocenteNombre { get; set; } = string.Empty; // ¡Añadir!
    public string MateriaNombre { get; set; } = string.Empty; // ¡Añadir!
    public string EstadoAsistencia { get; set; } = string.Empty; // ¡Añadir!
    public string NombreCarrera { get; set; } = string.Empty; // ¡Añadir!
    public int IdCarrera { get; set; }
}