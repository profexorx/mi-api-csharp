using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

// --- NUEVA MODIFICACIÓN: Lista en memoria para almacenar los usuarios ---
// Usamos una lista estática para que los datos persistan mientras el servidor esté encendido
List<object> listaUsuarios = new List<object>();
// ------------------------------------------------------------------------

// 1. Ruta POST: Recibe el payload del formulario y lo guarda en la lista
app.MapPost("/usuarios", (UsuarioPayload payload) =>
{
    if (string.IsNullOrWhiteSpace(payload.Nombre) || string.IsNullOrWhiteSpace(payload.Email))
    {
        return Results.BadRequest(new { error = "Datos incompletos", mensaje = "El payload debe incluir 'nombre' y 'email'." });
    }

    string patronEmail = @"^[^\s@]+@[^\s@]+\.[^\s@]+$";
    if (!Regex.IsMatch(payload.Email, patronEmail))
    {
        return Results.BadRequest(new { error = "Formato inválido", mensaje = "El correo electrónico no es válido." });
    }

    // Creamos el nuevo usuario con su ID único
    var nuevoUsuario = new
    {
        id = Random.Shared.Next(1, 10000),
        nombre = payload.Nombre,
        email = payload.Email,
        estado = "creado"
    };

    // Guardamos el usuario en nuestra lista interna
    listaUsuarios.Add(nuevoUsuario);

    return Results.Created($"/usuarios/{nuevoUsuario.id}", nuevoUsuario);
});

// 2. NUEVA RUTA GET: Devuelve la lista completa de usuarios como un PAYLOAD de respuesta
app.MapGet("/usuarios", () =>
{
    return Results.Ok(listaUsuarios);
});

var puerto = Environment.GetEnvironmentVariable("PORT") ?? "3000";
app.Run($"http://0.0.0:{puerto}");

public class UsuarioPayload
{
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
