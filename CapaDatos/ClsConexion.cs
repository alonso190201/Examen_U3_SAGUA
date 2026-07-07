using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class ClsConexion
    {
        // Aquí deberás cambiar la cadena de conexión según tu servidor SQL
        private static string cadenaConexion = "Server=.;Database=TecnoMarketDB;Integrated Security=True;";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}
