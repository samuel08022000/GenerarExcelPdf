// === USINGS NUEVOS PARA QUESTPDF ===
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

// !!! ATENCIÓN AQUÍ !!!
// Asegúrate de que los 'usings' para tus clases DTO e Interfaces
// sean correctos según tu proyecto.
// 
//using AsistenciaReporteDto.DTOs; // <- Descomenta y corrige esto
// using TuProyecto.Interfaces; // <- Descomenta y corrige esto

// Asumo que tu interfaz se llama IReportGenerator y tu DTO AsistenciaReporteDto
public class PdfGenerator : IReportGenerator
{
    public string MimeType => "application/pdf";
    public string FileExtension => ".pdf";

    public PdfGenerator()
    {
        // QuestPDF requiere que configures la licencia.
        // La 'Community' es gratis y 100% funcional.
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Generate(List<AsistenciaReporteDto> datos)
    {
        if (datos == null || !datos.Any())
        {
            // Genera un PDF vacío si no hay datos
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.Header().Text("Reporte de Asistencia").SemiBold().FontSize(20);
                    page.Content().Text("No se encontraron datos para el reporte.");
                });
            }).GeneratePdf();
        }

        // --- 1. Crear el Documento (con el nuevo estilo) ---
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                // Configuración de la página
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(style => style.FontSize(11));

                // --- 2. Título (Header) ---
                page.Header().Element(headerContainer =>
                {
                    headerContainer.Text($"Reporte de Asistencia: {datos.First().Carrera}")
                        .SemiBold().FontSize(20);
                });

                // --- 3. Contenido (La Tabla) ---
                page.Content().Element(contentContainer =>
                {
                    contentContainer.PaddingTop(1, Unit.Centimetre).Table(table =>
                    {
                        // --- 4. Definir Columnas ---
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.5f); // Fecha
                            columns.RelativeColumn(3f);   // Docente
                            columns.RelativeColumn(3f);   // Materia
                            columns.RelativeColumn(2f);   // Estado
                        });

                        // --- 5. Encabezado de la Tabla (CORREGIDO OTRA VEZ) ---
                        table.Header(header =>
                        {
                            // Aplicamos el estilo 'SemiBold' directamente al texto
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Fecha").SemiBold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Docente").SemiBold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Materia").SemiBold();
                            header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Estado").SemiBold();
                        });

                        // --- 6. Llenar la Tabla con Datos (CORREGIDO) ---
                        foreach (var item in datos)
                        {
                            // Estilo para celdas de datos
                            static IContainer DataCellStyle(IContainer container)
                            {
                                return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5);
                            }

                            table.Cell().Element(DataCellStyle).Text(item.Fecha.ToShortDateString());
                            table.Cell().Element(DataCellStyle).Text(item.Docente);
                            table.Cell().Element(DataCellStyle).Text(item.Materia);
                            table.Cell().Element(DataCellStyle).Text(item.Estado);
                        }
                    });
                });

                // --- 7. Footer (Número de página) ---
                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Página ");
                    x.CurrentPageNumber();
                    x.Span(" de ");
                    x.TotalPages();
                });
            });
        });

        // --- 7. Renderizar y Devolver Bytes ---
        return document.GeneratePdf();
    }
}