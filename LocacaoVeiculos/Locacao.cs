using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocacaoVeiculos
{
        public class Locacao
        {
            public Cliente Cliente { get; private set; }
            public Veiculo Veiculo { get; private set; }
            public int Dias { get; private set; }
            public double ValorTotal { get; private set; }
            public DateTime DataLocacao { get; private set; }

            public Locacao(Cliente cliente, Veiculo veiculo, int dias)
            {
                Cliente = cliente;
                Veiculo = veiculo;
                Dias = dias;
                DataLocacao = DateTime.Now;
                ValorTotal = Veiculo.CalcularValorLocacao(Dias);
                Veiculo.Disponivel = false;
            }
              public override string ToString()
            {
                return $"Cliente: {Cliente.Nome} | Veículo: {Veiculo.Modelo} | Dias: {Dias} | Total: R${ValorTotal:F2} | Data: {DataLocacao:dd/MM/yyyy}";
            }
        }
}