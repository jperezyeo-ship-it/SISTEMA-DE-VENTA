using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _00_base.Datos
{
    internal class Conexion
    {
        private string Base;
        private string Servidor;
        private string Usuario;
        private string Clave;
        private static Conexion Con = null;

        //Constructor de la Clase Conexion
        private Conexion()
        {
            this.Base = "TiendaEstrella"; // nombre de la base de datos
            this.Servidor = "DESKTOP-QTMKJ1O\\SQLEXPRESS"; //nombre del servidor
            this.Usuario = "sa"; //Usuario de la base de datos
            this.Clave = "Imtkd-2002"; //Contraseña de la base de datos
        }
        public SqlConnection crearconexion()
        {
            try
            {
                SqlConnection cadena = new SqlConnection();

                cadena.ConnectionString = "server=" + this.Servidor +
                                          "; database=" + this.Base +
                                          "; user id=" + this.Usuario +
                                          "; password=" + this.Clave + ";";

                return cadena;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al crear la conexión", ex);
            }
        }
        public static Conexion crearInstancia()
        {
            if (Con == null)
            {
                Con = new Conexion();
            }
            return Con;
        }
    }
}

