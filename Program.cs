using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

// Configurar CORS (opcional ahora que están en el mismo sitio, pero útil si usas Thunder Client)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors();

// --- NUEVAS LÍNEAS PARA SIMULAR/MOSTRAR EL HTML EN LA WEB ---
app.UseDefaultFiles();   // Busca automáticamente archivos como index.html
app.UseStaticFiles();    // Permite servir los archivos de la carpeta wwwroot
// ------------------------------------------------------------

// Ruta POST para recibir el Payload de usuarios
app.MapPost("/usuarios", (UsuarioPayload payload) =>
{
    Console.WriteLine($"Payload recibido: {payload.Nombre} ({payload.Email})");

    if (string.IsNullOrWhiteSpace(payload.Nombre) || string.IsNullOrWhiteSpace(payload.Email))
    {
        return Results.BadRequest(new { 
            error = "Datos incompletos", 
            mensaje = "El payload debe incluir obligatoriamente los campos 'nombre' y 'email'." 
        });
    }

    string patronEmail = @"^[^\s@]+@[^\s@]+\.[^\s@]+$";
    if (!Regex.IsMatch(payload.Email, patronEmail))
    {
        return Results.BadRequest(new { 
            error = "Formato inválido", 
            mensaje = "El correo electrónico no es válido. Asegúrate de usar un formato como 'ejemplo@dominio.com'." 
        });
    }

    var nuevoUsuario = new
    {
        id = Random.Shared.Next(1, 10000),
        nombre = payload.Nombre,
        email = payload.Email,
        estado = "creado"
    };

    return Results.Created($"/usuarios/{nuevoUsuario.id}", nuevoUsuario);
});

// app.Run("http://localhost:3000");

// Leer el puerto que nos asigne Railway, si no existe, usar el 3000 local
var puerto = Environment.GetEnvironmentVariable("PORT") ?? "3000";
app.Run($"http://0.0.0:{puerto}");


public class UsuarioPayload
{
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
