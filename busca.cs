using Mysqlx.Connection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APLICATIVO__ESCOLA
{
    public partial class busca : Form
    {
        public busca()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            string aluno, nome, nota, cadastro;

            

            aluno = Convert.ToString(e.ClickedItem.ToString());
            nota = Convert.ToString(e.ClickedItem.ToString());
            nome = Convert.ToString(e.ClickedItem.ToString());
            cadastro = nome.ToString();
            button1 = new System.Windows.Forms.Button();        
            button2 = new System.Windows.Forms.Button();    

               
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
