using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Capa_Vista_Seguridad;

namespace Capa_Vista_Contabilidad
{
    public partial class Frm_Ejecucion : Form
    {
        public Frm_Ejecucion()
        {
            InitializeComponent();
            Capa_Vista_Seguridad.Frm_Seguridad loginForm = new Capa_Vista_Seguridad.Frm_Seguridad();
            loginForm.ShowDialog();
        }
    }
}
