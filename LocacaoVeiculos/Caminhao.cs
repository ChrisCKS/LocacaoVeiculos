using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocacaoVeiculos
{
    public class Caminhao : Veiculo
    {

        private const double ValorDiaria = 200.0;
        public Caminhao(string placa, string modelo, string cor, int ano)
        {
            Placa = placa;
            Modelo = modelo;
            Cor = cor;
            Ano = ano;
        }

        public override double CalcularValorLocacao(int dias)
        {
            return ValorDiaria * dias;
        }

        public override string ToString()
        {
            return "Tipo: Caminhão |" + base.ToString() + "| Valor Diária: R$" + ValorDiaria;
        }
    }
}
