using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio;
using Datos;
namespace Negocio
{
    public class CategoriaNegocio
    {
        public List<Categoria> listarrr()
        {
            CategoriaDatos datos = new CategoriaDatos();
            return datos.listar();
        }


    }
}
