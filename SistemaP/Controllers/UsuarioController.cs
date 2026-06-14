using MySql.Data.MySqlClient;
using SistemaP.Database;
using System.Data;

namespace SistemaP.Controllers
{
    public class UsuarioController
    {
        Conexion cn = new Conexion();

        public DataTable ObtenerUsuarios()
        {
            DataTable dt = new DataTable();

            string sql = @"SELECT u.IdUsuario,
                                  u.Nombre,
                                  u.Correo,
                                  r.NombreRol
                           FROM Usuarios u
                           INNER JOIN Roles r
                           ON u.IdRol = r.IdRol";

            MySqlDataAdapter da =
                new MySqlDataAdapter(sql, cn.AbrirConexion());

            da.Fill(dt);

            cn.CerrarConexion();

            return dt;
        }

        public bool GuardarUsuario(string nombre,
                                   string correo,
                                   int idRol)
        {
            string sql =
                @"INSERT INTO Usuarios
                  (Nombre, Correo, IdRol)
                  VALUES
                  (@Nombre, @Correo, @IdRol)";

            MySqlCommand cmd =
                new MySqlCommand(sql, cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@Nombre", nombre);
            cmd.Parameters.AddWithValue("@Correo", correo);
            cmd.Parameters.AddWithValue("@IdRol", idRol);

            int filas = cmd.ExecuteNonQuery();

            cn.CerrarConexion();

            return filas > 0;
        }
    }
}