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
    public class ClsProductoDAL
    {
        public List<ClsProducto> Listar()
        {
            List<ClsProducto> lista = new List<ClsProducto>();
            using (SqlConnection conexion = ClsConexion.ObtenerConexion())
            {
                try
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("sp_ListarProductos", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new ClsProducto()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Nombre = dr["Nombre"].ToString(),
                            Precio = Convert.ToDecimal(dr["Precio"]),
                            Stock = Convert.ToInt32(dr["Stock"]),
                            CategoriaId = Convert.ToInt32(dr["CategoriaId"]),
                            Categoria = new ClsCategoria()
                            {
                                Id = Convert.ToInt32(dr["CategoriaId"]),
                                Nombre = dr["CategoriaNombre"].ToString()
                            }
                        });
                    }
                }
                catch
                {
                    lista = new List<ClsProducto>();
                }
            }
            return lista;
        }

        public bool Registrar(ClsProducto obj)
        {
            bool respuesta = false;
            using (SqlConnection conexion = ClsConexion.ObtenerConexion())
            {
                try
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("sp_RegistrarProducto", conexion);
                    cmd.Parameters.AddWithValue("Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("Precio", obj.Precio);
                    cmd.Parameters.AddWithValue("Stock", obj.Stock);
                    cmd.Parameters.AddWithValue("CategoriaId", obj.CategoriaId);
                    cmd.CommandType = CommandType.StoredProcedure;
                    int filasAfectadas = cmd.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                        respuesta = true;
                }
                catch
                {
                    respuesta = false;
                }
            }
            return respuesta;
        }

        public bool Editar(ClsProducto obj)
        {
            bool respuesta = false;
            using (SqlConnection conexion = ClsConexion.ObtenerConexion())
            {
                try
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("sp_EditarProducto", conexion);
                    cmd.Parameters.AddWithValue("Id", obj.Id);
                    cmd.Parameters.AddWithValue("Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("Precio", obj.Precio);
                    cmd.Parameters.AddWithValue("Stock", obj.Stock);
                    cmd.Parameters.AddWithValue("CategoriaId", obj.CategoriaId);
                    cmd.CommandType = CommandType.StoredProcedure;
                    int filasAfectadas = cmd.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                        respuesta = true;
                }
                catch
                {
                    respuesta = false;
                }
            }
            return respuesta;
        }

        public bool Eliminar(int id)
        {
            bool respuesta = false;
            using (SqlConnection conexion = ClsConexion.ObtenerConexion())
            {
                try
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("sp_EliminarProducto", conexion);
                    cmd.Parameters.AddWithValue("Id", id);
                    cmd.CommandType = CommandType.StoredProcedure;
                    int filasAfectadas = cmd.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                        respuesta = true;
                }
                catch
                {
                    respuesta = false;
                }
            }
            return respuesta;
        }

        public List<ClsProducto> BuscarPorNombre(string nombre)
        {
            List<ClsProducto> lista = new List<ClsProducto>();
            using (SqlConnection conexion = ClsConexion.ObtenerConexion())
            {
                try
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("sp_BuscarProductosPorNombre", conexion);
                    cmd.Parameters.AddWithValue("Nombre", nombre);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new ClsProducto()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Nombre = dr["Nombre"].ToString(),
                            Precio = Convert.ToDecimal(dr["Precio"]),
                            Stock = Convert.ToInt32(dr["Stock"]),
                            CategoriaId = Convert.ToInt32(dr["CategoriaId"]),
                            Categoria = new ClsCategoria()
                            {
                                Id = Convert.ToInt32(dr["CategoriaId"]),
                                Nombre = dr["CategoriaNombre"].ToString()
                            }
                        });
                    }
                }
                catch
                {
                    lista = new List<ClsProducto>();
                }
            }
            return lista;
        }

        public List<ClsProducto> ListarAgotados()
        {
            List<ClsProducto> lista = new List<ClsProducto>();
            using (SqlConnection conexion = ClsConexion.ObtenerConexion())
            {
                try
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("sp_ListarProductosAgotados", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new ClsProducto()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Nombre = dr["Nombre"].ToString(),
                            Precio = Convert.ToDecimal(dr["Precio"]),
                            Stock = Convert.ToInt32(dr["Stock"]),
                            CategoriaId = Convert.ToInt32(dr["CategoriaId"]),
                            Categoria = new ClsCategoria()
                            {
                                Id = Convert.ToInt32(dr["CategoriaId"]),
                                Nombre = dr["CategoriaNombre"].ToString()
                            }
                        });
                    }
                }
                catch
                {
                    lista = new List<ClsProducto>();
                }
            }
            return lista;
        }

        public List<ClsProducto> ListarPorCategoria(int categoriaId)
        {
            List<ClsProducto> lista = new List<ClsProducto>();
            using (SqlConnection conexion = ClsConexion.ObtenerConexion())
            {
                try
                {
                    conexion.Open();
                    SqlCommand cmd = new SqlCommand("sp_ListarProductosPorCategoria", conexion);
                    cmd.Parameters.AddWithValue("CategoriaId", categoriaId);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        lista.Add(new ClsProducto()
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Nombre = dr["Nombre"].ToString(),
                            Precio = Convert.ToDecimal(dr["Precio"]),
                            Stock = Convert.ToInt32(dr["Stock"]),
                            CategoriaId = Convert.ToInt32(dr["CategoriaId"]),
                            Categoria = new ClsCategoria()
                            {
                                Id = Convert.ToInt32(dr["CategoriaId"]),
                                Nombre = dr["CategoriaNombre"].ToString()
                            }
                        });
                    }
                }
                catch
                {
                    lista = new List<ClsProducto>();
                }
            }
            return lista;
        }
    }
}
