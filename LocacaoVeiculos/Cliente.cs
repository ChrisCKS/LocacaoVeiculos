using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocacaoVeiculos
{
    public class Cliente: Pessoa
    {
        public Cliente(string nome, int idade, string cpf) : base(nome, idade, cpf)
        {

        }

        public override string ToString()
        {
            return "Nome: " + Nome + "| Idade: " + Idade + "| CPF: " + CPF;
        }
    }
}
