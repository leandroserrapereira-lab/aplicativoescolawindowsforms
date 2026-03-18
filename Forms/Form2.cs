using cadastroprofessor;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APLICATIVO__ESCOLA
{
    public partial class Form2 : Form
    {
        public string nome;
        public string datansdcimento;
        public string telefone;
        public string cidade;
        public string estado;
        public string usuario;
        private string cpf;
        public string senha;
        MySqlCommand comando;
        string sql;
       
        
        
          
         
        public Form2()
        {
            InitializeComponent();
        }

        private void btncadastrar_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            nome = textnome.Text;
            telefone =textelefone.Text;
            cpf = textcpf.Text;
            datansdcimento = datansdcimento.Trim();

            try

            {
                Conexao Abrirconexao;
                sql = "SELECT * FROM professor WHERE usuario = @usuario  AND senha = @senha";
                comando = new MySqlCommand();
                // responsável por ler dados retornados do banco de dados 
                MySqlDataReader reader;
                // responsável por preencher  os  dados  retornados   do  banco  de dados  em  um  DaTable ou Dataset
                MySqlDataAdapter adapter = new MySqlDataAdapter();

            } catch (Exception ex) {

               Close();


                FindForm();
                {
                    if (comando == null)
                    {
                        comando = new MySqlCommand();
                    } else if (comando == null) {
                        comando = new MySqlCommand();
                        while (comando != null)
                        {
                            comando = new MySqlCommand();
                        }
                       
                        
                           
                        








                    }
    }

        private void textBairro_TextChanged(object sender, EventArgs e)
        {

        }
    
