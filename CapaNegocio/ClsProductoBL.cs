using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class ClsProductoBL
    {
        private ClsProductoDAL objDAL = new ClsProductoDAL();

        public List<ClsProducto> Listar()
        {
            return objDAL.Listar();
        }

        public bool Registrar(ClsProducto obj, out string mensaje)
        {
            mensaje = string.Empty;
            if (string.IsNullOrEmpty(obj.Nombre))
                mensaje = "El nombre del producto es obligatorio";
            else if (obj.Precio <= 0)
                mensaje = "El precio debe ser mayor a 0";
            else if (obj.Stock < 0)
                mensaje = "El stock no puede ser negativo";

            if (string.IsNullOrEmpty(mensaje))
                return objDAL.Registrar(obj);
            else
                return false;
        }

        public bool Editar(ClsProducto obj, out string mensaje)
        {
            mensaje = string.Empty;
            if (obj.Id <= 0)
                mensaje = "El id del producto es obligatorio";
            else if (string.IsNullOrEmpty(obj.Nombre))
                mensaje = "El nombre del producto es obligatorio";
            else if (obj.Precio <= 0)
                mensaje = "El precio debe ser mayor a 0";
            else if (obj.Stock < 0)
                mensaje = "El stock no puede ser negativo";

            if (string.IsNullOrEmpty(mensaje))
                return objDAL.Editar(obj);
            else
                return false;
        }

        public bool Eliminar(int id, out string mensaje)
        {
            mensaje = string.Empty;
            if (id <= 0)
                mensaje = "El id del producto es obligatorio";

            if (string.IsNullOrEmpty(mensaje))
                return objDAL.Eliminar(id);
            else
                return false;
        }

        public List<ClsProducto> BuscarPorNombre(string nombre)
        {
            return objDAL.BuscarPorNombre(nombre);
        }

        public List<ClsProducto> ListarAgotados()
        {
            return objDAL.ListarAgotados();
        }

        public List<ClsProducto> ListarPorCategoria(int categoriaId)
        {
            return objDAL.ListarPorCategoria(categoriaId);
        }
    }
}
