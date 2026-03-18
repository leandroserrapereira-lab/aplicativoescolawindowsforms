using Org.BouncyCastle.Crypto.Digests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APLICATIVO__ESCOLA
{
    public class aluno

    {
        public string nomealuno {  get; set; }

        public string datanascimento { get; set; }
        public string datanascimentoResponsavel {  get; set; }
        public string turmas {  get; set; }
        public string _idaluno { get; set; }
        public string _telefoneResponsavel { get; set; }
        public string _cpfResponsavel { get; set; }
        public aluno(string nomealunofrm, string datanascimentoalunofrm, string cpfalunofrm)

        {
            nomealuno = nomealunofrm;


        }

        













    }
}
