using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class ReporteController : ControllerBase
{
    private readonly ReporteService _reporteService;

    // Inyección del servicio
    public ReporteController(ReporteService reporteService)
    {
        _reporteService = reporteService;
    }

    // Endpoint: GET /api/reporte/asistencia?idCarrera=1&formato=excel&fechaInicio=2025-10-20&fechaFin=2025-10-21
    [HttpGet("asistencia")]
    public IActionResult GenerarReporteAsistencia(
        [FromQuery] int idCarrera,
        [FromQuery] string formato,
        [FromQuery] DateTime fechaInicio,
        [FromQuery] DateTime fechaFin)
    {
        try
        {
            string nombreArchivo;
            string mimeType;

            // Llamar al servicio para generar el reporte
            byte[] fileBytes = _reporteService.GenerarReporte(idCarrera, formato, fechaInicio, fechaFin, out nombreArchivo, out mimeType);

            if (fileBytes.Length == 0)
            {
                // Manejar el caso del PDF (si aún no lo has implementado o si el formato es inválido)
                return BadRequest($"Error: No se pudo generar el reporte para el formato '{formato}'.");
            }

            // === ESTO ES CLAVE PARA LA DESCARGA EN EL FRONT-END ===
            // Retornar el archivo binario con el tipo MIME y nombre correctos
            return File(fileBytes, mimeType, nombreArchivo);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception)
        {
            // Aquí puedes agregar un logger si lo tienes configurado
            return StatusCode(500, "Error interno del servidor al generar el reporte.");
        }
    }
}