using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class ClsCategoriaBL
    {
        private ClsCategoriaDAL objDAL = new ClsCategoriaDAL();

        public List<ClsCategoria> Listar()
        {
            return objDAL.Listar();
        }
    }
}
