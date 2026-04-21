using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Divisor_CSV
{
    public partial class FormInicio : Form
    {
        public FormInicio()
        {
            InitializeComponent();
        }

        private void btnDividirCSV_Click_1(object sender, EventArgs e)
        {
            // Abrir tela para seleção e divisão de arquivos CSV
            Form1 formDividirCSV = new Form1();
            formDividirCSV.Show();
            this.Hide(); // Esconder a tela atual
        }

        private void btnDividirXML_Click_1(object sender, EventArgs e)
        {
            // Abrir tela para seleção e divisão de arquivos XML
            FormDividirXML formDividirXML = new FormDividirXML();
            formDividirXML.Show();
            this.Hide(); // Esconder a tela atual
        }
    }
}
