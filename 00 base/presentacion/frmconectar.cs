using _00_base.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _00_base.presentacion
{
    public partial class frmconectar : Form
    {
        private bool _conexionValidada;

        public frmconectar()
        {
            InitializeComponent();
            button2.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _conexionValidada = false;
            button2.Enabled = false;
            SqlConnection sqlcon = Conexion.crearInstancia().crearconexion();

            try
            {
                sqlcon.Open();
                _conexionValidada = true;
                button2.Enabled = true;
                MessageBox.Show("Conexión Exitosa");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message);
            }
            finally
            {
                sqlcon.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!_conexionValidada)
            {
                return;
            }

            try
            {
                // Cargar dinámicamente el ensamblado SISTEMA DE VENTA
                string rutaEnsamblado = System.IO.Path.Combine(
                    System.IO.Path.GetDirectoryName(Application.ExecutablePath),
                    "SISTEMA DE VENTA.exe"
                );

                if (!System.IO.File.Exists(rutaEnsamblado))
                {
                    // Si no está en el directorio de ejecución, buscar en la carpeta del proyecto
                    rutaEnsamblado = System.IO.Path.Combine(
                        System.IO.Path.GetDirectoryName(Application.ExecutablePath),
                        "..",
                        "..",
                        "..",
                        "SISTEMA DE VENTA",
                        "bin",
                        "Debug",
                        "SISTEMA DE VENTA.exe"
                    );
                }

                Assembly ensamblado = Assembly.LoadFrom(rutaEnsamblado);
                Type tipoLogin = ensamblado.GetType("SISTEMA_DE_VENTA.login");

                if (tipoLogin != null)
                {
                    Form formularioLogin = (Form)Activator.CreateInstance(tipoLogin);
                    this.Hide();
                    formularioLogin.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo encontrar el formulario login en SISTEMA DE VENTA");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir SISTEMA DE VENTA: " + ex.Message);
            }
        }
    }
}
