using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
namespace Dominio
{
    public class Articulo
    {
        public int Id { get; set; }
        [DisplayName("Código")]
        public string Codigo { get; set; }
        public decimal Precio { get; set; }
        [DisplayName("Modelo")]
        public string Nombre { get; set; }
        [DisplayName("Descripción")]
        public string Descripcion { get; set; }

        [DisplayName("Imagen")]
        public string UrlImagen { get; set; }

        public Marca Marca { get; set; }

        public Categoria Categoria { get; set; }

        public Articulo()
        {
            Marca = new Marca();
            Categoria = new Categoria();
        }
    }
}
