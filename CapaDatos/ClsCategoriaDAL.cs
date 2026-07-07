using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class ClsCategoriaDAL
    {
        public List<ClsCategoria> Listar()
        {
            List<ClsCategoria> lista = new List<ClsCategoria>();
            using (SqlConnection conexion = ClsConexion.ObtenerConexion())
            {
                try
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("sp_ListarCategorias", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new ClsCategoria()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Nombre = dr["Nombre"].ToString()
                        });
                    }
                }
                catch
                {
                    lista = new List<ClsCategoria>();
                }
            }
            return lista;
        }
    }
}
