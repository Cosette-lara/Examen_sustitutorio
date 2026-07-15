using ExamenProductosAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Agrega los controladores.
builder.Services.AddControllers();

// Personaliza los mensajes de validación.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var mensajes = context.ModelState.Values
            .SelectMany(valor => valor.Errors)
            .Select(error =>
                string.IsNullOrWhiteSpace(error.ErrorMessage)
                    ? "Los datos enviados no son válidos."
                    : error.ErrorMessage
            )
            .Distinct()
            .ToList();

        return new BadRequestObjectResult(new
        {
            mensaje = string.Join(" ", mensajes)
        });
    };
});

// Obtiene la cadena de conexión.
var cadenaConexion =
    builder.Configuration.GetConnectionString("ConexionSQL")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'ConexionSQL'."
    );

// Registra Entity Framework Core con SQL Server.
builder.Services.AddDbContext<ProductosDbContext>(options =>
{
    options.UseSqlServer(cadenaConexion);
});

// Configura Swagger.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Manejo general de errores no controlados.
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            mensaje =
                "Ocurrió un error interno al procesar la solicitud."
        });
    });
});

// Habilita Swagger.
app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "API de Productos v1"
    );

    options.DocumentTitle = "Examen API Productos";
    options.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();

app.MapControllers();

app.Run();