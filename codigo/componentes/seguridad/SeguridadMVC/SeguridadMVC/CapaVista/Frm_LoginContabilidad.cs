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
using Capa_Vista_Contabilidad;

namespace Capa_Vista_Seguridad
{
    public partial class Frm_LoginContabilidad : Form
    {
        public Frm_LoginContabilidad()
        {
            InitializeComponent();
            
            Capa_Vista_Contabilidad.Frm_Ejecucion frm_Ejecucion = new Capa_Vista_Contabilidad.Frm_Ejecucion();
            frm_Ejecucion.Show();

        }
    }
}
