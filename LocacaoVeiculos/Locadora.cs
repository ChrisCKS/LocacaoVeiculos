using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocacaoVeiculos
{
    public class Locadora
    {
        private List<Cliente> clientes;
        private List<Veiculo> veiculos;
        private List<Locacao> locacoes;

        public Locadora()
        {
            clientes = new List<Cliente>();
            veiculos = new List<Veiculo>();
            locacoes = new List<Locacao>();
        }

        public void CadastrarCliente(Cliente cliente)
        {
            if (clientes.Exists(c => c.CPF == cliente.CPF)) //Exists retorna true se tiver um elemento que passe na condição; false caso contrário.
            {                                           //usado lambda, "c" é cada elemento, e depois a condição que sera testada. retorna true
                Console.WriteLine("Cliente já cadastrado");
            }
            else
            {
                clientes.Add(cliente);      //Add para adicionar o cliente
                Console.WriteLine("Cliente cadastrado com sucesso");
            }
        }

        public void CadastrarVeiculo(Veiculo veiculo)
        {
            if (veiculos.Exists(v => v.Placa == veiculo.Placa))
            {
                Console.WriteLine("Veículo já cadastrado");
            }
            else
            {
                veiculos.Add(veiculo);
                veiculo.Disponivel = true; // se o veículo está disponível
                Console.WriteLine("Veículo cadastrado com sucesso");
            }
        }

        public void RegistrarLocacao(Cliente cliente, Veiculo veiculo, int dias)
        {
            if (!veiculo.Disponivel)
            {
                Console.WriteLine("Veículo indisponível");
                return;
            }

            Locacao locacao = new Locacao(cliente, veiculo, dias);
            locacoes.Add(locacao);
            veiculo.Disponivel = false; // marca o veículo como alugado
            Console.WriteLine("Locação registrada com sucesso");
        }

        public void ListarClientes()
        {
            if (clientes.Exists(c => true))
            {
                Console.WriteLine("Clientes cadastrados:");
                for (int i = 0; i < clientes.Count; i++)  //Count retorna quantos elementos estão armazenados na lista
                    Console.WriteLine($"{i} - {clientes[i]}");
            }
            else
            {
                Console.WriteLine("Nenhum cliente cadastrado");
            }
        }

        public void ListarVeiculos()
        {
            if (veiculos.Exists(v => true)) // verifica se há algum veículo
            {
                Console.WriteLine("Veículos cadastrados:");
                for (int i = 0; i < veiculos.Count; i++)
                    Console.WriteLine($"{i} - {veiculos[i]}");
            }
            else
            {
                Console.WriteLine("Nenhum veículo cadastrado.");
            }
        }

        public void ListarLocacoes()
        {
            if (locacoes.Exists(l => true)) // verifica se tem alguma locação
            {
                Console.WriteLine("Locações registradas: ");
                for (int i = 0; i < locacoes.Count; i++)
                    Console.WriteLine(locacoes[i]);
            }
            else
            {
                Console.WriteLine("Nenhuma locação registrada");
            }
        }

        public Cliente ObterCliente(int id)
        {
            if (id >= 0 && id < clientes.Count)
                return clientes[id];
            return null;
        }

        public Veiculo ObterVeiculo(int id)
        {
            if (id >= 0 && id < veiculos.Count)
                return veiculos[id];
            return null;
        }
    }
}
