using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio;
using Datos;

namespace Negocio
{
    public class ArticuloNegocio
    {
        public List<Articulo> listar()
        {
            ArticuloDatos datos = new ArticuloDatos();

            return datos.listar();
        }
        public Articulo buscarPorId(int id)
        {
            ArticuloDatos datos = new ArticuloDatos();
            return datos.buscarPorId(id);

        }
        public void agregarArticulo(Articulo nuevo)
        {
            ArticuloDatos datos = new ArticuloDatos();
            if (string.IsNullOrWhiteSpace(nuevo.Codigo))
                throw new ArgumentException("El código es obligatorio");

            if (datos.existeCodigo(nuevo.Codigo))             
                throw new ArgumentException("Ya existe un codigo igual a este");

            if (nuevo.Precio <= 0)
                throw new ArgumentException("El precio debe ser mayor a 0");
                

            datos.agregarArticulo(nuevo);
        }

       

    }

}
