using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4_COMPRAS
{
    public partial class compras : Form
    {
        public compras()
        {
            InitializeComponent();
            buttonPRODUCTOS.Click += buttonPRODUCTOS_Click;
            buttonVENTA.Click += buttonVENTA_Click;
            buttonCOMPRAS.Click += buttonCOMPRAS_Click;
            buttonINVENTARIO.Click += buttonINVENTARIO_Click;
            buttonCREDITO.Click += buttonCREDITO_Click;
            buttonCORTE.Click += buttonCORTE_Click;
        }

        private void AbrirFormulario(string nombreEnsamblado, string nombreTipo)
        {
            try
            {
                string ruta = System.IO.Path.Combine(
                    System.IO.Path.GetDirectoryName(Application.ExecutablePath),
                    nombreEnsamblado + ".exe"
                );

                if (!System.IO.File.Exists(ruta))
                {
                    ruta = System.IO.Path.Combine(
                        System.IO.Path.GetDirectoryName(Application.ExecutablePath),
                        "..", "..", "..", nombreEnsamblado, "bin", "Debug", nombreEnsamblado + ".exe"
                    );
                }

                if (!System.IO.File.Exists(ruta))
                {
                    MessageBox.Show($"No se encontró el archivo: {ruta}");
                    return;
                }

                System.Reflection.Assembly asm = System.Reflection.Assembly.LoadFrom(ruta);
                Type tipo = asm.GetType(nombreTipo);

                if (tipo == null)
                {
                    MessageBox.Show($"No se encontró el tipo: {nombreTipo}\n\nTipos disponibles: {string.Join(", ", asm.GetTypes().Select(t => t.FullName))}");
                    return;
                }

                Form form = (Form)Activator.CreateInstance(tipo);
                Hide();
                form.ShowDialog();
                Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir formulario: {ex.Message}\n\n{ex.StackTrace}");
            }
        }

        private void labelCLaveproducto_Click(object sender, EventArgs e)
        {

        }

        private void textBoxclaveproducto_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelFORMA_DE_PAGO_Click(object sender, EventArgs e)
        {

        }

        private void buttonPRODUCTOS_Click(object sender, EventArgs e)
        {
            AbrirFormulario("3 PRODUCTOS", "_3_PRODUCTOS.productos");
        }

        private void buttonVENTA_Click(object sender, EventArgs e)
        {
            AbrirFormulario("2 VENTA", "_2_VENTA.venta");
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
