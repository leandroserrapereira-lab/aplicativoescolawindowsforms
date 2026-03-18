using APLICATIVO__ESCOLA;
using cadastroprofessor;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;


namespace APLICATIVO__ESCOLA
{
    public class professor
    {

        public string nome;
        public string datanacimento;
        public string estado;
        public string usuario;
        public string cpf;
        public string senha;

        Conexao conexao = new Conexao();
        string sql;
      
        MySqlCommand comando;
        public professor(string nomeConst, string datanascimentoConst, string cidadeConst, string cpfConst, string telefoneConst, string senhaConst, string usuarioConst) {


            usuario = usuarioConst;
        }

        public void CadastrarProfessor()
        {
            try
            {
                conexao.abriconexao();// aqui vamos abrir a  conexão  com  o banco de dados  através  do método Abrirconexão() da classe conexão.
                sql = "INSERT INTO professor (nome,dataNascimento,telefone,cpf, estado, cidade, usuario,senha)VALUES" +
                    "(@nome,@dataNascimento,@telefone,@cpf,@estado,@cidade,@usuario,@senha)";
                comando = new MySqlCommand(sql, conexao.conexao);
                comando.Parameters.AddWithValue("@nome", usuario.Length);
                comando.Parameters.AddWithValue("@dataNascimento", datanacimento.Length);
                comando.Parameters.AddWithValue("@telefone",
                comando.Parameters.AddWithValue("@cpf", cpf.Length));
                comando.Parameters.AddWithValue("@estado", estado.Length);
                comando.Parameters.AddWithValue("@email", usuario);
                comando.Parameters.AddWithValue("@senha", senha);


                comando.ExecuteNonQuery();
                MessageBox.Show("professor  cadastrado com sucesso");
                limpacampo();
            }
            catch (Exception ex)
            {

                MessageBox.Show("professor não cadastrado.erro:" + ex.Message);
            }

            finally
            {
                conexao.fecharconexao();
            }
        }
        

        public void limpacampo()
        {

        }
    }
}