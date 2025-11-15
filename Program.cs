using OfficeOpenXml;
// Usings necesarios para la inyección de dependencias (se asume que están implícitos en .NET 8)
// using Microsoft.Extensions.DependencyInjection; 

// === INICIO DEL CÓDIGO ===

// Configuramos la licencia estática para la versión 6.x.
// Esto es reconocido y elimina la excepción de runtime.
ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<ReporteService>();
builder.Services.AddControllers();

// Eliminar el código complicado de AddOptions o AddEpplus que causaba errores.

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();