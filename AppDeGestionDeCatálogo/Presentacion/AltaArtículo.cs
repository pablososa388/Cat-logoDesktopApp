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
using Presentacion.Validaciones;
using System.Configuration;
using System.IO;
namespace Presentacion
{
    public partial class AltaArtículo : Form
    {
        private List<IValidacion> validaciones;
        private OpenFileDialog archivo = null;
        private Articulo articulo = null;
        public AltaArtículo()
        {
            InitializeComponent();
        }
        public AltaArtículo(Articulo articulillo)
        {
            InitializeComponent();
            this.articulo = articulillo;
            Text = "Modificar Artículo";
        }

        private void btnCancelarAdd_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AltaArtículo_Load(object sender, EventArgs e)
        {

            MarcaNegocio marcaNegocio = new MarcaNegocio();
            CategoriaNegocio categoriaNegocio = new CategoriaNegocio();
            try
            {
                cboxCategoriaAdd.DataSource = categoriaNegocio.listarrr();
                cboxCategoriaAdd.ValueMember = "Id";
                cboxCategoriaAdd.DisplayMember = "Descripcion";
                cboxCategoriaAdd.SelectedIndex = -1;

                cboxMarcaAdd.DataSource = marcaNegocio.listarrr();
                cboxMarcaAdd.ValueMember = "Id";
                cboxMarcaAdd.DisplayMember = "Descripcion";
                cboxMarcaAdd.SelectedIndex = -1;
             
                validaciones = new List<IValidacion>();
                validaciones.Add(new ValidacionTexto(txtCodigoAdd, lblErrorCodigo));
                validaciones.Add(new ValidacionTexto(txtPrecioAdd, lblErrorPrecio));
                validaciones.Add(new ValidacionComboBox(cboxCategoriaAdd, lblErrorCategoria));
                validaciones.Add(new ValidacionComboBox(cboxMarcaAdd, lblErrorMarca));
                validaciones.Add(new ValidacionPrecio(txtPrecioAdd, lblErrorPrecio));
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void btnAddArticulo_Click(object sender, EventArgs e)
        {
            
            Articulo articulo = new Articulo();
            ArticuloNegocio negocio = new ArticuloNegocio(); 
            bool chequeo = true;

            foreach (IValidacion v in validaciones)
            {
                if (!v.validar())
                    chequeo = false;

            }
            if (!chequeo)
                return;
            try
            {

                string origin = txtImagenAdd.Text;
                string rutaFinal = origin;
                if (!(string.IsNullOrWhiteSpace(origin)) && (!origin.ToLower().StartsWith("http"))) // puede usarse tambien esto en vez de toupper , StringComparison.OrdinalIgnoreCase
                {
                    string carpeta= Environment.ExpandEnvironmentVariables(ConfigurationManager.AppSettings["CarpetaImagenes"]);
                    Directory.CreateDirectory(carpeta);

                    string destiny= Path.Combine(carpeta, Path.GetFileName(origin));
                    if (origin != destiny)
                        File.Copy(origin, destiny, true);
                        rutaFinal = destiny; 
                }

                articulo.UrlImagen = rutaFinal;
                articulo.Id = articulo.Id;
                articulo.Codigo = txtCodigoAdd.Text;
                articulo.Nombre = txtModeloAdd.Text;
                articulo.Descripcion = txtDescripcionAdd.Text;
                articulo.Precio = decimal.Parse(txtPrecioAdd.Text);
                articulo.Marca = (Marca)cboxMarcaAdd.SelectedItem;
                articulo.Categoria = (Categoria)cboxCategoriaAdd.SelectedItem;
                negocio.agregarArticulo(articulo);

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

            Close();
        }


        private void btnAddImagen_Click(object sender, EventArgs e)
        {
            archivo = new OpenFileDialog();
            archivo.Filter= "JPG|*.jpg|PNG|*.png|GIF|*.gif";
            if (archivo.ShowDialog() == DialogResult.OK)
            {
                txtImagenAdd.Text = archivo.FileName;
                cargarImg(archivo.FileName);
                
            }
        }


        private void cargarImg(string imagen)
        {
            try
            {
                pboxAdd.Load(imagen);
            }
            catch (Exception)
            {

                pboxAdd.Load("https://media.istockphoto.com/id/1980276924/vector/no-photo-thumbnail-graphic-element-no-found-or-available-image-in-the-gallery-or-album-flat.jpg?s=612x612&w=0&k=20&c=ZBE3NqfzIeHGDPkyvulUw14SaWfDj2rZtyiKv3toItk=");
            }
        }





    }
}
