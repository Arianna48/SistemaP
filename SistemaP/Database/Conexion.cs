using MySql.Data.MySqlClient;

namespace SistemaP.Database
{
    public class Conexion
    {
        private MySqlConnection conexion =
            new MySqlConnection(
                "server=localhost;database=sistemausuarios;uid=root;pwd=;");

        public MySqlConnection AbrirConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Closed)
            {
                conexion.Open();
            }

            return conexion;
        }

        public void CerrarConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Open)
            {
                conexion.Close();
            }
        }
    }
}
