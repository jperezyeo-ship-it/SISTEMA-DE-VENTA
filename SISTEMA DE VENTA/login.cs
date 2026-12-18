using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SISTEMA_DE_VENTA
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
            Label credenciales = new Label
            {
                Text = "Admin: admin / 1234   Cajeros: cajero1 / 2345, cajero2 / 3456",
                Location = new System.Drawing.Point(12, 350),
                Size = new System.Drawing.Size(262, 30),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 7.5F),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            panel1.Controls.Add(credenciales);
        }

        private void ENTRADA_Click(object sender, EventArgs e)
        {
            AppUser usuario;
            try
            {
                usuario = SalesStore.Current.Authenticate(ING_USUARIO.Text, ING_CONTRASEÑA.Text);
            }
            catch (Exception ex)
            {
                SalesUi.ShowError(ex);
                return;
            }

            if (usuario != null)
            {
                using (var dashboard = new DashboardForm(usuario))
                {
                    Hide();
                    dashboard.ShowDialog();
                    Show();
                }
                ING_CONTRASEÑA.Clear();
                ING_USUARIO.Focus();
                return;
            }

            MessageBox.Show("Usuario o contraseña incorrectos.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ING_CONTRASEÑA.Clear();
            ING_CONTRASEÑA.Focus();
        }

        private void ING_USUARIO_TextChanged(object sender, EventArgs e)
        {

        }

        private void ING_CONTRASEÑA_TextChanged(object sender, EventArgs e)
        {

        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
