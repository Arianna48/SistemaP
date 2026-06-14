namespace SistemaP
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnProbar = new System.Windows.Forms.Button();
            this.dgvRoles = new System.Windows.Forms.DataGridView();
            this.btnMostrarRoles = new System.Windows.Forms.Button();
            this.btnGuardarRol = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRol = new System.Windows.Forms.TextBox();
            this.btnActualizarRol = new System.Windows.Forms.Button();
            this.btnEliminarRol = new System.Windows.Forms.Button();
            this.btnUsuario = new System.Windows.Forms.Button();
            this.btnRoles = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoles)).BeginInit();
            this.SuspendLayout();
            // 
            // btnProbar
            // 
            this.btnProbar.Location = new System.Drawing.Point(12, 317);
            this.btnProbar.Name = "btnProbar";
            this.btnProbar.Size = new System.Drawing.Size(90, 30);
            this.btnProbar.TabIndex = 0;
            this.btnProbar.Text = "Probar";
            this.btnProbar.UseVisualStyleBackColor = true;
            this.btnProbar.Click += new System.EventHandler(this.btnProbar_Click);
            // 
            // dgvRoles
            // 
            this.dgvRoles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRoles.Location = new System.Drawing.Point(12, 101);
            this.dgvRoles.Name = "dgvRoles";
            this.dgvRoles.Size = new System.Drawing.Size(313, 194);
            this.dgvRoles.TabIndex = 2;
            this.dgvRoles.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRoles_CellContentClick);
            // 
            // btnMostrarRoles
            // 
            this.btnMostrarRoles.Location = new System.Drawing.Point(218, 317);
            this.btnMostrarRoles.Name = "btnMostrarRoles";
            this.btnMostrarRoles.Size = new System.Drawing.Size(107, 30);
            this.btnMostrarRoles.TabIndex = 3;
            this.btnMostrarRoles.Text = "Mostrar Roles";
            this.btnMostrarRoles.UseVisualStyleBackColor = true;
            this.btnMostrarRoles.Click += new System.EventHandler(this.btnMostrarRoles_Click);
            // 
            // btnGuardarRol
            // 
            this.btnGuardarRol.Location = new System.Drawing.Point(240, 70);
            this.btnGuardarRol.Name = "btnGuardarRol";
            this.btnGuardarRol.Size = new System.Drawing.Size(85, 25);
            this.btnGuardarRol.TabIndex = 4;
            this.btnGuardarRol.Text = "Guardar";
            this.btnGuardarRol.UseVisualStyleBackColor = true;
            this.btnGuardarRol.Click += new System.EventHandler(this.btnGuardarRol_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Nombre del Rol";
            // 
            // txtRol
            // 
            this.txtRol.Location = new System.Drawing.Point(15, 70);
            this.txtRol.Name = "txtRol";
            this.txtRol.Size = new System.Drawing.Size(118, 20);
            this.txtRol.TabIndex = 6;
            // 
            // btnActualizarRol
            // 
            this.btnActualizarRol.Location = new System.Drawing.Point(153, 70);
            this.btnActualizarRol.Name = "btnActualizarRol";
            this.btnActualizarRol.Size = new System.Drawing.Size(81, 25);
            this.btnActualizarRol.TabIndex = 7;
            this.btnActualizarRol.Text = "Actualizar";
            this.btnActualizarRol.UseVisualStyleBackColor = true;
            // 
            // btnEliminarRol
            // 
            this.btnEliminarRol.Location = new System.Drawing.Point(108, 317);
            this.btnEliminarRol.Name = "btnEliminarRol";
            this.btnEliminarRol.Size = new System.Drawing.Size(94, 30);
            this.btnEliminarRol.TabIndex = 8;
            this.btnEliminarRol.Text = "Eliminar";
            this.btnEliminarRol.UseVisualStyleBackColor = true;
            this.btnEliminarRol.Click += new System.EventHandler(this.btnEliminarRol_Click);
            // 
            // btnUsuario
            // 
            this.btnUsuario.Location = new System.Drawing.Point(53, 12);
            this.btnUsuario.Name = "btnUsuario";
            this.btnUsuario.Size = new System.Drawing.Size(80, 29);
            this.btnUsuario.TabIndex = 9;
            this.btnUsuario.Text = "Abrir Usuarios";
            this.btnUsuario.UseVisualStyleBackColor = true;
            this.btnUsuario.Click += new System.EventHandler(this.btnUsuario_Click);
            // 
            // btnRoles
            // 
            this.btnRoles.Location = new System.Drawing.Point(218, 12);
            this.btnRoles.Name = "btnRoles";
            this.btnRoles.Size = new System.Drawing.Size(80, 29);
            this.btnRoles.TabIndex = 10;
            this.btnRoles.Text = "Abrir Rol";
            this.btnRoles.UseVisualStyleBackColor = true;
            this.btnRoles.Click += new System.EventHandler(this.btnRoles_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(337, 359);
            this.Controls.Add(this.btnRoles);
            this.Controls.Add(this.btnUsuario);
            this.Controls.Add(this.btnEliminarRol);
            this.Controls.Add(this.btnActualizarRol);
            this.Controls.Add(this.txtRol);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnGuardarRol);
            this.Controls.Add(this.btnMostrarRoles);
            this.Controls.Add(this.dgvRoles);
            this.Controls.Add(this.btnProbar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoles)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnProbar;
        private System.Windows.Forms.DataGridView dgvRoles;
        private System.Windows.Forms.Button btnMostrarRoles;
        private System.Windows.Forms.Button btnGuardarRol;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRol;
        private System.Windows.Forms.Button btnActualizarRol;
        private System.Windows.Forms.Button btnEliminarRol;
        private System.Windows.Forms.Button btnUsuario;
        private System.Windows.Forms.Button btnRoles;
    }
}

