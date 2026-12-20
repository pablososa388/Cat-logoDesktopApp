using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion.Validaciones
{
    public class ValidacionPrecio: IValidacion
   
    {
        private TextBox txtTexto;
        private Label lblError;

        public ValidacionPrecio(TextBox txt, Label lbl)
        {
   
            txtTexto = txt;
            lblError = lbl;
            txt.Enter += (sender, e) => limpiar();

        }



        public bool validar()
        {


            bool vacio = string.IsNullOrWhiteSpace(txtTexto.Text);
            if (vacio)
            {
                lblError.Visible = true;
                lblError.Text = "Campo obligatorio";
                txtTexto.BackColor = ColorTranslator.FromHtml("#D96C6C");
                return false;
            }
            decimal precio;
            if (!decimal.TryParse(txtTexto.Text, out precio))
            {
                MessageBox.Show("Ingrese un precio válido", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblError.Visible = false;

                return false;

            }
            else
                lblError.Visible = false;
            
            txtTexto.BackColor = SystemColors.Window;

            return true;
        }
        private void limpiar()
        {
            txtTexto.BackColor = SystemColors.Window;
            lblError.Visible = false;
        }
    }
}
