using SistemaP.Controllers;
using SistemaP.Database;
using SistemaP.Views;
using System;
using System.Windows.Forms;

namespace SistemaP
{
    public partial class Form1 : Form
    {
        int idRolSeleccionado = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void name_Click(object sender, EventArgs e)
        {

        }

        private void btnProbar_Click(object sender, EventArgs e)
        {
            try
            {
                Conexion cn = new Conexion();

                cn.AbrirConexion();

                MessageBox.Show("Conexión exitosa");

                cn.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMostrarRoles_Click(object sender, EventArgs e)
        {
            RolController rol = new RolController();

            dgvRoles.DataSource = rol.ObtenerRoles();
        }

        private void btnGuardarRol_Click(object sender, EventArgs e)
        {
            if (txtRol.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese un nombre de rol");
                return;
            }

            RolController rol = new RolController();

            bool resultado = rol.GuardarRol(txtRol.Text);

            if (resultado)
            {
                MessageBox.Show("Rol guardado correctamente");

                dgvRoles.DataSource = rol.ObtenerRoles();

                txtRol.Clear();
            }
            else
            {
                MessageBox.Show("Error al guardar");
            }
        }

        private void dgvRoles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idRolSeleccionado = Convert.ToInt32(
                    dgvRoles.Rows[e.RowIndex].Cells["IdRol"].Value);

                txtRol.Text =
                    dgvRoles.Rows[e.RowIndex].Cells["NombreRol"].Value.ToString();
            }
        }
        private void dgvRoles_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void btnActualizarRol_Click(object sender, EventArgs e)
        {
            if (idRolSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un rol");
                return;
            }

            RolController rol = new RolController();

            bool resultado =
                rol.ActualizarRol(
                    idRolSeleccionado,
                    txtRol.Text);

            if (resultado)
            {
                MessageBox.Show("Rol actualizado correctamente");

                dgvRoles.DataSource = rol.ObtenerRoles();

                txtRol.Clear();

                idRolSeleccionado = 0;
            }
            else
            {
                MessageBox.Show("Error al actualizar");
            }
        }

        private void btnEliminarRol_Click(object sender, EventArgs e)
        {
            if (idRolSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un rol");
                return;
            }

            DialogResult respuesta =
                MessageBox.Show(
                    "¿Desea eliminar este rol?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                RolController rol = new RolController();

                bool resultado =
                    rol.EliminarRol(idRolSeleccionado);

                if (resultado)
                {
                    MessageBox.Show("Rol eliminado correctamente");

                    dgvRoles.DataSource =
                        rol.ObtenerRoles();

                    txtRol.Clear();

                    idRolSeleccionado = 0;
                }
            }
        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {
            FrmUsuarios frm = new FrmUsuarios();
            frm.Show();
        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            FrmRoles frm = new FrmRoles();
            frm.Show();
        }
    }
}