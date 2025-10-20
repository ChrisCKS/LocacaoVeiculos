using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocacaoVeiculos
{
    public abstract class Pessoa
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public string CPF { get; set; }

        protected Pessoa(string nome, int idade, string cpf)    //Construtor
        {                               //Protected é acessivel dentro da própria classe e nas classes que herdarem dela
            Nome = nome;
            Idade = idade;
            CPF = cpf;
        }
    }
}
