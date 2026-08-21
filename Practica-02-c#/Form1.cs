using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_JesusDelacruz_02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string Nombre = txtNombre.Text;
            MessageBox.Show($"Bienbenido {Nombre}" , "gracias por visitarnos xd" , MessageBoxButtons.OKCancel);
        }
    }
}
