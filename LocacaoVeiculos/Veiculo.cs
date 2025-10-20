using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocacaoVeiculos
{
    public abstract class Veiculo
    {
        public string Placa { get; set; }
        public string Cor { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }
        public abstract double CalcularValorLocacao(int dias);

        public bool Disponivel { get; set; } = true; //Disponibilidade do veiculo

        public double ValorDiaria { get; set; }

        public override string ToString()
        {
            string status = Disponivel ? "Disponível" : "Alugado";
            return "Modelo: " + Modelo +  "| Placa: " + Placa + "| Ano: " + Ano + "| Cor: " + Cor + "| Status: " + status;
        }

    }
}