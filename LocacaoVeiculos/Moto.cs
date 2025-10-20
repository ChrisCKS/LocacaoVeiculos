using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocacaoVeiculos
{
    public class Moto : Veiculo
    {
        private const double ValorDiaria = 50.0;
        public Moto(string placa, string modelo, string cor, int ano)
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
            return "Tipo: Moto |" +  base.ToString() + "| Valor Diária: R$" + ValorDiaria;
        }
    }
}
