using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion.Validaciones
{
    public class ValidacionComboBox : IValidacion
    {
        private ComboBox cbox;
        private Label lblerror;

        public ValidacionComboBox(ComboBox combobx, Label lbl)
        {
            cbox = combobx;
            lblerror = lbl;
        }


        public bool validar()
        {

            bool vacio = cbox.SelectedIndex<0;
            if (vacio)
            {
                lblerror.Visible = true;
                cbox.BackColor = ColorTranslator.FromHtml("#D96C6C");
            }

            else
                lblerror.Visible = false;
            return !vacio;
        }
    }
}
