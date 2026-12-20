using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion.Validaciones
{
    internal interface IValidacion
    {
        bool validar();
    }
}
