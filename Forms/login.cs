using cadastroprofessor;
using MySql.Data.MySqlClient;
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
    public partial class login : Form

    {
        Conexao conexao;
        MySqlCommand comando;
        public string sql;


        public login()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void login_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 telaCadastro = new Form2();
            telaCadastro.ShowDialog();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                conexao.abriconexao();
                sql = "SELEC *FROM professor WHERE usuario = @usuario AND senha = @senha";
                comando = new MySqlCommand(sql, conexao.conexao);
                MySqlDataReader reader;
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                adapter.SelectCommand = comando;
                comando.Parameters.AddWithValue("@usuario", textBox1.Text);
                comando.Parameters.AddWithValue("@senha", textBox2.Text);
                reader = comando.ExecuteReader();
                if (reader.Read())
                {
                    MessageBox.Show("Login realizado com sucesso");
                    Sessaosistema.idusuario = reader["cpf"].ToString
                    Sessaosistema.nomeusuario = reader["nome"].ToString;
                    reader.Close();
                    conexao.fecharconexao();
                    this.Hide();
                    Form1 menuForm1 = new.Form1;
                    menuForm1.ShowDialog();
                    this.Dispose();

                }
                else
                {
                    MessageBox.Show(" usuário ou senha incorretos. tente novamente.");
                    conexao.fecharconexao();
                }

            } catch (Exception ex) {
                {
                    MessageBox.Show("erro ao realizar login. erro:" + ex.Message);
                    conexao.fecharconexao();
                }
            }
        }
    }
}


                
                 