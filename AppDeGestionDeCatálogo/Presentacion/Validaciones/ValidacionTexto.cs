using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion.Validaciones
{
    public class ValidacionTexto : IValidacion
    {
        private TextBox txtTexto;
        private Label lblError;

        public ValidacionTexto(TextBox txt, Label lbl)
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
                txtTexto.BackColor = ColorTranslator.FromHtml("#D96C6C");



            }
            else
                lblError.Visible = false;


            return !vacio;
        }
        private void limpiar()
        {
            txtTexto.BackColor = SystemColors.Window;
            lblError.Visible = false;

        }
    }
}
