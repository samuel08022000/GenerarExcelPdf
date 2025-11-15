using System.Collections.Generic;
using System.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

public class ExcelGenerator : IReportGenerator
{
    // Define los metadatos del archivo
    public string MimeType => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    public string FileExtension => ".xlsx";

    public ExcelGenerator()
    {
        // Se requiere la asignación estática para EPPlus v5 y v6 (versiones estables)
        // Esto asume que tienes EPPlus v6.0.x
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    public byte[] Generate(List<AsistenciaReporteDto> datos)
    {
        if (datos == null || !datos.Any()) return new byte[0];

        using (var package = new ExcelPackage())
        {
            var ws = package.Workbook.Worksheets.Add("Asistencia por Carrera");

            // --- ESTILOS Y TÍTULO ---

            // Título Principal
            ws.Cells["A1:E1"].Merge = true;
            ws.Cells["A1"].Value = $"Reporte de Asistencia: {datos[0].Carrera}";
            ws.Cells["A1"].Style.Font.Size = 14;
            ws.Cells["A1"].Style.Font.Bold = true;
            ws.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            // Encabezados de la tabla (Fila 3)
            string[] headers = { "Fecha", "Docente", "Materia", "Estado Asistencia", "Carrera" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cells[3, i + 1].Value = headers[i];
                ws.Cells[3, i + 1].Style.Font.Bold = true;
                ws.Cells[3, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[3, i + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                ws.Cells[3, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }

            // --- LLENADO DE DATOS ---

            for (int i = 0; i < datos.Count; i++)
            {
                int fila = i + 4; // Empezar en la fila 4 (después del título y encabezados)
                ws.Cells[fila, 1].Value = datos[i].Fecha.ToShortDateString();
                ws.Cells[fila, 2].Value = datos[i].Docente;
                ws.Cells[fila, 3].Value = datos[i].Materia;
                ws.Cells[fila, 4].Value = datos[i].Estado;
                ws.Cells[fila, 5].Value = datos[i].Carrera;

                // Aplicar bordes a las celdas de datos
                ws.Cells[fila, 1, fila, 5].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }

            // Ajustar el ancho de las columnas
            ws.Cells[ws.Dimension.Address].AutoFitColumns();

            return package.GetAsByteArray();
        }
    }
}