using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1_VENTA
{
    public partial class menu : Form
    {
        public menu()
        {
            InitializeComponent();
        }

        private void AbrirFormulario(string nombreEnsamblado, string nombreTipo)
        {
            try
            {
                string ruta = System.IO.Path.Combine(
                    System.IO.Path.GetDirectoryName(Application.ExecutablePath),
                    "..", "..", "..", nombreEnsamblado, "bin", "Debug", nombreEnsamblado + ".exe"
                );

                Assembly asm = Assembly.LoadFrom(ruta);
                Form form = (Form)Activator.CreateInstance(asm.GetType(nombreTipo));
                this.Hide();
                form.ShowDialog();
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void buttonVENTA_Click(object sender, EventArgs e)
        {
            AbrirFormulario("2 VENTA", "_2_VENTA.venta");
        }

        private void buttonPRODUCTOS_Click(object sender, EventArgs e)
        {
            AbrirFormulario("3 PRODUCTOS", "_3_PRODUCTOS.productos");
        }

        private void buttonCOMPRAS_Click(object sender, EventArgs e)
        {
            AbrirFormulario("4 COMPRAS", "_4_COMPRAS.compras");
        }

        private void buttonINVENTARIO_Click(object sender, EventArgs e)
        {
            AbrirFormulario("5 INVENTARIO", "_5_INVENTARIO.inventario");
        }

        private void buttonCREDITO_Click(object sender, EventArgs e)
        {
            AbrirFormulario("6 CREDITO", "_6_CREDITO.credito");
        }

        private void buttonCORTE_Click(object sender, EventArgs e)
        {
            AbrirFormulario("7 CORTE CAJA", "_7_CORTE_CAJA.corte_caja");
        }
    }
}
