using System.Collections.Generic;

public interface IReportGenerator
{
    // Todos los generadores deben tener un método para generar bytes
    byte[] Generate(List<AsistenciaReporteDto> datos);

    // Todos deben tener un tipo MIME
    string MimeType { get; }

    // Todos deben tener una extensión de archivo
    string FileExtension { get; }
}