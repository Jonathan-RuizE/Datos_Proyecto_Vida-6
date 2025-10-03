using Microsoft.EntityFrameworkCore;
using Proyecto_main.Data;

var builder = WebApplication.CreateBuilder(args);

// Obtener el puerto dinámico de Render
var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";

// Configurar Kestrel con el puerto correcto
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(int.Parse(port));
});

// 🔹 Agregar DbContext con MariaDB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(11, 0, 3))
    )
);

// Agregar servicios de controllers
builder.Services.AddControllers();

var app = builder.Build();
// Servir archivos estáticos
app.UseDefaultFiles(); // Permite que index.html sea la página raíz
app.UseStaticFiles();  // Sirve archivos desde wwwroot

// Mapear controllers
app.MapControllers();

app.Run();
