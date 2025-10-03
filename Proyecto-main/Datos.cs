using System;
using Microsoft.Data.SqlClient;

public class Datos
{
    // Ajusta el servidor, usuario y contraseña según tu entorno
    private string connectionString = "Server=host.docker.internal;Database=ProyectoVida;User Id=sa;Password=TuPassword123;TrustServerCertificate=True;";

    public void GuardarRegistro(
        string nombre,
        string apellidos,
        string tipoDocumento,
        string numeroDocumento,
        string correo,
        DateTime fechaNacimiento,
        string contrasena)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"
                INSERT INTO Logins
                (Nombre, Apellidos, TipoDocumento, NumeroDocumento, Correo, FechaNacimiento, Contrasena, LoginTime)
                VALUES
                (@Nombre, @Apellidos, @TipoDocumento, @NumeroDocumento, @Correo, @FechaNacimiento, @Contrasena, @LoginTime)";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Nombre", System.Data.SqlDbType.NVarChar).Value = nombre;
                cmd.Parameters.Add("@Apellidos", System.Data.SqlDbType.NVarChar).Value = apellidos;
                cmd.Parameters.Add("@TipoDocumento", System.Data.SqlDbType.NVarChar).Value = tipoDocumento;
                cmd.Parameters.Add("@NumeroDocumento", System.Data.SqlDbType.NVarChar).Value = numeroDocumento;
                cmd.Parameters.Add("@Correo", System.Data.SqlDbType.NVarChar).Value = correo;
                cmd.Parameters.Add("@FechaNacimiento", System.Data.SqlDbType.Date).Value = fechaNacimiento;
                cmd.Parameters.Add("@Contrasena", System.Data.SqlDbType.NVarChar).Value = contrasena;
                cmd.Parameters.Add("@LoginTime", System.Data.SqlDbType.DateTime).Value = DateTime.Now;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
