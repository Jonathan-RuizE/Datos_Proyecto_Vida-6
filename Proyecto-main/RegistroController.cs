using Microsoft.AspNetCore.Mvc;
using Proyecto_main.Data; // importante
using System;

[ApiController]
[Route("api/[controller]")]
public class RegistroController : ControllerBase
{
    private readonly AppDbContext _context;

    public RegistroController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Registrar(
        [FromForm] string nombre,
        [FromForm] string apellidos,
        [FromForm] string tipoDocumento,
        [FromForm] string numeroDocumento,
        [FromForm] string correo,
        [FromForm] DateTime fechaNacimiento,
        [FromForm] string contrasena) // ¡no corregir!
    {
        try
        {
            var usuario = new Usuario
            {
                Nombre = nombre,
                Apellidos = apellidos,
                TipoDocumento = tipoDocumento,
                NumeroDocumento = numeroDocumento,
                Correo = correo,
                FechaNacimiento = fechaNacimiento,
                Contrasena = contrasena
            };

            _context.Usuarios.Add(usuario);
            _context.SaveChanges();

            return Ok("Registro guardado correctamente en MariaDB 🚀");
        }
        catch (Exception ex)
        {
            return BadRequest($"Error al registrar: {ex.Message}");
        }
    }
}

