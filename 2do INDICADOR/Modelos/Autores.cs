using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2do_INDICADOR.Modelos
{
    internal class Autores
    {
        public DataTable Obtener()
        {
           Conexion cnn = new Conexion();
            try
            {
                cnn.conectar()
                string consulta = "SELECT * FROM Autores";
                SqlCommand comando = new SqlCommand(consulta; cnn.ObtenerConexion());
                DataTable adaptador = new DataTable();
                adaptador.Fill(dt);
                return dt;
    
            }catch (Exception ex)
            {
                MessageBox.show("error:" + ex.ToString());
                return null;
            }
            finally 
            {
                cnn.desconectar();
            }
        }
    }
}
