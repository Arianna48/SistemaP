using MySql.Data.MySqlClient;
using SistemaP.Database;
using System.Data;

namespace SistemaP.Controllers
{
    public class RolController
    {
        Conexion cn = new Conexion();

        public DataTable ObtenerRoles()
        {
            DataTable dt = new DataTable();

            string consulta = "SELECT * FROM Roles";

            MySqlDataAdapter da =
                new MySqlDataAdapter(
                    consulta,
                    cn.AbrirConexion());

            da.Fill(dt);

            cn.CerrarConexion();

            return dt;
        }

        public bool GuardarRol(string nombreRol)
        {
            string sql = "INSERT INTO Roles(NombreRol) VALUES(@NombreRol)";

            MySqlCommand cmd =
                new MySqlCommand(sql, cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@NombreRol", nombreRol);

            int filas = cmd.ExecuteNonQuery();

            cn.CerrarConexion();

            return filas > 0;
        }
        public bool ActualizarRol(int idRol, string nombreRol)
        {
            string sql =
                "UPDATE Roles SET NombreRol=@NombreRol WHERE IdRol=@IdRol";

            MySqlCommand cmd =
                new MySqlCommand(sql, cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@NombreRol", nombreRol);
            cmd.Parameters.AddWithValue("@IdRol", idRol);

            int filas = cmd.ExecuteNonQuery();

            cn.CerrarConexion();

            return filas > 0;
        }
        public bool EliminarRol(int idRol)
        {
            string sql = "DELETE FROM Roles WHERE IdRol=@IdRol";

            MySqlCommand cmd =
                new MySqlCommand(sql, cn.AbrirConexion());

            cmd.Parameters.AddWithValue("@IdRol", idRol);

            int filas = cmd.ExecuteNonQuery();

            cn.CerrarConexion();

            return filas > 0;
        }
    }
}