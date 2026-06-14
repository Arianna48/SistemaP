using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaP.Controllers;
using SistemaP.Database;
using MySql.Data.MySqlClient;

namespace SistemaP.Views
{
    public partial class FrmUsuarios : Form
    {
        public FrmUsuarios()
        {
            InitializeComponent();

            CargarRoles();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void CargarRoles()
        {
            Conexion cn = new Conexion();

            string sql = "SELECT * FROM Roles";

            MySqlDataAdapter da =
                new MySqlDataAdapter(sql, cn.AbrirConexion());

            DataTable dt = new DataTable();

            da.Fill(dt);

            cmbRol.DataSource = dt;

            cmbRol.DisplayMember = "NombreRol";

            cmbRol.ValueMember = "IdRol";

            cn.CerrarConexion();
        }
    }
}
