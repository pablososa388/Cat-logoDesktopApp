using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Dominio;
namespace Negocio
{
    public class MarcaNegocio
    {
        public List<Marca> listarrr()
        {

            MarcaDatos datos = new MarcaDatos();

            return datos.listar(); 
        }
    }
}
