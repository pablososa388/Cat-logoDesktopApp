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
    public partial class Catálogo : Form
    {
        public Catálogo()
        {
            InitializeComponent();
        }
        private List<Articulo> listaArticulos;
       
        private void Catálogo_Load(object sender, EventArgs e)
        {
            cargar();
        }
        private void cargar()
        {
            ArticuloNegocio articulos = new ArticuloNegocio();
            try
            {
                listaArticulos = articulos.listar();
                dgvArticulos.DataSource = listaArticulos;
                ocultarColumnas();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }

        }
        private void ocultarColumnas()
        {
            dgvArticulos.Columns["Id"].Visible = false;
            dgvArticulos.Columns["Codigo"].Visible = false;
            dgvArticulos.Columns["Descripcion"].Visible = false;
            dgvArticulos.Columns["UrlImagen"].Visible = false;
            dgvArticulos.Columns["Precio"].Visible = false;
        }
        private void cargarImg(string imagen)
        {
            try
            {
                pboxArticGral.Load(imagen);
            }
            catch (Exception ex)
            {

                pboxArticGral.Load("https://media.istockphoto.com/id/1980276924/vector/no-photo-thumbnail-graphic-element-no-found-or-available-image-in-the-gallery-or-album-flat.jpg?s=612x612&w=0&k=20&c=ZBE3NqfzIeHGDPkyvulUw14SaWfDj2rZtyiKv3toItk=");
            }
        }

        private void dgvArticulos_SelectionChanged(object sender, EventArgs e)
        {
            if ( dgvArticulos.CurrentRow != null)
            {
                Articulo selecc = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
                cargarImg(selecc.UrlImagen);

            }

        }

        private void dgvArticulos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {   
            if (e.RowIndex >= 0 && dgvArticulos.CurrentRow != null)
               
            try
            {
                Articulo artSelecc = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
                FrmDetalle detalle = new FrmDetalle(artSelecc);
                detalle.ShowDialog();
                cargar();

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void BtnDetalle_Click(object sender, EventArgs e)
        {
            Articulo seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
            FrmDetalle detalle = new FrmDetalle(seleccionado);
            detalle.ShowDialog();
            cargar();

        }

        private void txtFiltroRapido_TextChanged(object sender, EventArgs e)
        {
            List<Articulo> listaFiltrada = new List<Articulo>();
            string filtrado = txtFiltroRapido.ForeColor == Color.Gray ? "" : txtFiltroRapido.Text;

            if (filtrado.Length>=2)
            {
                listaFiltrada = listaArticulos.FindAll(x => x.Nombre.ToUpper().Contains(filtrado.ToUpper()) || x.Marca.Descripcion.ToUpper().Contains(filtrado.ToUpper()) || x.Categoria.Descripcion.ToUpper().Contains(filtrado.ToUpper()));
            }
            else
            {
                listaFiltrada = listaArticulos;
            }
            dgvArticulos.DataSource = null;
            dgvArticulos.DataSource = listaFiltrada;
            ocultarColumnas();
            
        }

        private void txtFiltroRapido_Enter(object sender, EventArgs e)
        {
            if (txtFiltroRapido.Text == "Buscar")
            {
                txtFiltroRapido.Text = "";
                txtFiltroRapido.ForeColor = Color.Black;
            }
        }

        private void txtFiltroRapido_Leave(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtFiltroRapido.Text))
            {
                txtFiltroRapido.ForeColor = Color.Gray;
                txtFiltroRapido.Text = "Buscar";
            }

        }

        private void btnAgregarGral_Click(object sender, EventArgs e)
        {
            AltaArtículo alta = new AltaArtículo();
            alta.ShowDialog();
            cargar();
        }
    }   
}
