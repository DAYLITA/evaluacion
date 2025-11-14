using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace _2do_INDICADOR
{
    internal class Conexion
    {
        SqlConnection conexion = new SqlConnection("Database=informatica_app;Data Sourse=192.168.10.2;Userid=sa,Password=Hyp3rn10Pr0_;TrustServerCertificate=true");

        public void conectar()

        {
            if (conexion.State != System.Data.ConnectionState.Open)

            {
                conexion.Open();
            }
        }
        public void desconectar()


        {
            if (conexion.State == System.Data.ConnectionState.Open)


            {
                conexion.Close();

            }
        }
        public SqlConnection obtenerconexin()
        {
            return conexion;
        }

    }
}
