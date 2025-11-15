using System;
using System.Collections.Generic;
using System.Linq;
using OfficeOpenXml; // Aunque no generamos aquí, se necesita para AsistenciaReporteDto si no se separa
// using TuProyecto.Models.Entities; // Necesario si la Entidad estuviera en otro namespace
// using TuProyecto.Models.DTOs; // Necesario para AsistenciaReporteDto
// using TuProyecto.Generators; // Necesario para IReportGenerator, ExcelGenerator, PdfGenerator

public class ReporteService
{
    private readonly Dictionary<string, IReportGenerator> _generators;

    public ReporteService()
    {
        // Inicializa los generadores. Esto simula la inyección de dependencias.
        _generators = new Dictionary<string, IReportGenerator>(StringComparer.OrdinalIgnoreCase)
        {
            // Nota: Aquí se inicializan las clases que contienen la lógica de archivo separada.
            {"excel", new ExcelGenerator()},
            {"pdf", new PdfGenerator()}
        };
    }

    // === 1. SIMULACIÓN DE LA CONSULTA A LA BD (Responsabilidad 1: Obtener Datos) ===
    private List<AsistenciaReporteDto> ObtenerDatosSimulados(int idCarrera, DateTime inicio, DateTime fin)
    {
        // 1. Datos simulados (usando la estructura de la entidad Asistencia)
        var datosDeLaBD = new List<Asistencia>
        {
            // Datos para la Carrera 1 (Ingeniería de Sistemas) - El docente Freddy
            new Asistencia { Fecha = new DateTime(2025, 10, 20), DocenteNombre = "Freddy", MateriaNombre = "Algoritmos", EstadoAsistencia = "Presente", NombreCarrera = "Ing. Sistemas", IdCarrera = 1 },
            new Asistencia { Fecha = new DateTime(2025, 10, 20), DocenteNombre = "Karla", MateriaNombre = "Bases de Datos", EstadoAsistencia = "Ausente", NombreCarrera = "Ing. Sistemas", IdCarrera = 1 },
            new Asistencia { Fecha = new DateTime(2025, 10, 21), DocenteNombre = "Freddy", MateriaNombre = "Algoritmos", EstadoAsistencia = "Presente", NombreCarrera = "Ing. Sistemas", IdCarrera = 1 },
            new Asistencia { Fecha = new DateTime(2025, 10, 21), DocenteNombre = "Gonzalo", MateriaNombre = "Cálculo I", EstadoAsistencia = "Presente", NombreCarrera = "Ing. Sistemas", IdCarrera = 1 },
            
            // Datos para la Carrera 2 (Contaduría)
            new Asistencia { Fecha = new DateTime(2025, 10, 20), DocenteNombre = "Danna", MateriaNombre = "Contabilidad Básica", EstadoAsistencia = "Presente", NombreCarrera = "Contaduría", IdCarrera = 2 },
            new Asistencia { Fecha = new DateTime(2025, 10, 22), DocenteNombre = "Danna", MateriaNombre = "Contabilidad Básica", EstadoAsistencia = "Ausente", NombreCarrera = "Contaduría", IdCarrera = 2 }
        };

        // 2. Filtrado y Mapeo (simulando la conversión de Entidad a DTO)
        return datosDeLaBD
            .Where(a => a.IdCarrera == idCarrera && a.Fecha.Date >= inicio.Date && a.Fecha.Date <= fin.Date)
            .OrderBy(a => a.Fecha)
            .Select(a => new AsistenciaReporteDto // Mapeo al DTO
            {
                Fecha = a.Fecha,
                Docente = a.DocenteNombre,
                Materia = a.MateriaNombre,
                Estado = a.EstadoAsistencia,
                Carrera = a.NombreCarrera
            })
            .ToList();
    }

    // === 2. MÉTODO PRINCIPAL DE GENERACIÓN (Responsabilidad 2: Coordinación) ===
    public byte[] GenerarReporte(int idCarrera, string formato, DateTime inicio, DateTime fin, out string nombreArchivo, out string mimeType)
    {
        // 1. Obtener Datos de la Simulación
        var datos = ObtenerDatosSimulados(idCarrera, inicio, fin);

        // Manejo de No Data
        if (!datos.Any())
        {
            nombreArchivo = string.Empty;
            mimeType = string.Empty;
            return new byte[0];
        }

        // 2. Seleccionar Generador (coordinación)
        if (!_generators.TryGetValue(formato, out var generator))
        {
            throw new ArgumentException("Formato de reporte no soportado. Use 'excel' o 'pdf'.");
        }

        // 3. Generar Archivo y Metadatos
        string nombreCarrera = datos.First().Carrera;

        mimeType = generator.MimeType;
        nombreArchivo = $"Reporte_Asistencia_{nombreCarrera}_{inicio:yyyyMMdd}_a_{fin:yyyyMMdd}{generator.FileExtension}";

        // La complejidad de creación del archivo está en el generador (ExcelGenerator o PdfGenerator)
        return generator.Generate(datos);
    }
}