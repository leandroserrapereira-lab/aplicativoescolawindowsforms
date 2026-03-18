using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net.Configuration;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;

namespace cadastroprofessor
{
    public class Conexao

    {
        //informação para conexão
        // server, database,user,password

        string server = "localhost";
        string aplicativoescola;
        string user = "root";
        string password = "";
        string database = "database";
        public MySqlConnection conexao;
        public void abriconexao()
        {

            //string de conexão
            string caminhoconexao = $"server={server};database={database};user={user};password={password}";
            conexao = new MySqlConnection(caminhoconexao);
            try
            {
                conexao.Open();


            }
            catch (Exception ex)
            {
                MessageBox.Show("erro ao abrir conexão: " + ex.Message);

            }
        }

        public void fecharconexao()
        {

            //string de conexão
            string caminhoconexao = $"server={server};database={database};user={user};password={password}";
            conexao = new MySqlConnection(caminhoconexao);
            try
            {
                conexao.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("erro ao fechar conexão: " + ex.Message);



            }

        }
    }

}