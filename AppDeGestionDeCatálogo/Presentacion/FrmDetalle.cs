using Dominio;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FrmDetalle : Form
    {
        private Articulo articulo = null;
        public FrmDetalle()
        {

            
            InitializeComponent();
        }
        public FrmDetalle(Articulo articulo)
        {

            InitializeComponent();
            this.articulo = articulo;
            Text = "Detalle del artículo";
        }

        private void FrmDetalle_Load(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();
            try
            {
                Articulo completo = negocio.buscarPorId(articulo.Id);

                if(completo != null)
                {
                    txtMarca.Text = completo.Marca.Descripcion;
                    txtModelo.Text = completo.Nombre;
                    txtCategoria.Text = completo.Categoria.Descripcion;
                    txtPrecio.Text = completo.Precio.ToString("N2");
                    txtCodigo.Text = completo.Codigo;
                    txtDescripcion.Text = completo.Descripcion;
                    pboxDetalle.Load(completo.UrlImagen);

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }


        }

        private void btnImagenModificar_Click(object sender, EventArgs e)
        {
           //hacer helper de cargarImg, de btnModificar y ver algun otro q se repita.
        }
    }
}
