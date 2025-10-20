using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocacaoVeiculos
{
    public class Carro: Veiculo
    {
        private const double ValorDiaria = 100.0;
        public Carro(string placa, string modelo, string cor, int ano) 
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
            return "Tipo: Carro |" + base.ToString() + "| Valor Diária: R$" + ValorDiaria;
        }
    }
}

