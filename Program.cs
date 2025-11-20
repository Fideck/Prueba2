using SistemaReservas.Data;
using SistemaReservas.Services;
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<Repositorio>();
builder.Services.AddSingleton<ReservaService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); // OpenAPI nativo

var app = builder.Build();

// Swagger nativo en .NET 10
if (app.Environment.IsDevelopment())
{
    app.MapGet("/swagger/v1/swagger.json", () => Results.Json(new { title = "Sistema Reservas API", version = "v1" }));
    // Nota: el UI de Swagger completo con OpenAPI nativo requiere Blazor u otra librería
}

app.UseAuthorization();
app.MapControllers();

app.Run();
