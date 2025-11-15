public class AsistenciaReporteDto
{
    public DateTime Fecha { get; set; }
    public string Docente { get; set; } = string.Empty; // ¡Añadir!
    public string Materia { get; set; } = string.Empty; // ¡Añadir!
    public string Estado { get; set; } = string.Empty; // ¡Añadir!
    public string Carrera { get; set; } = string.Empty; // ¡Añadir!
}