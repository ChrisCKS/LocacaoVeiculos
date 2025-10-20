using LocacaoVeiculos;

Locadora locadora = new Locadora();
int opcao;

do
{
    Console.WriteLine(" MENU LOCADORA ");
    Console.WriteLine("1 - Cadastrar Cliente");
    Console.WriteLine("2 - Cadastrar Veículo");
    Console.WriteLine("3 - Alugar Veículo");
    Console.WriteLine("4 - Listar Clientes");
    Console.WriteLine("5 - Listar Veículos");
    Console.WriteLine("6 - Listar Locações");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opção: ");

    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Idade: ");
            int idade = int.Parse(Console.ReadLine());

            Console.Write("CPF: ");
            string cpf = Console.ReadLine();

            Cliente cliente = new Cliente(nome, idade, cpf);
            locadora.CadastrarCliente(cliente);
        break;

        case 2:
            Console.Write("Tipo de veículo (1-Carro, 2-Moto, 3-Caminhão): ");
            int tipo = int.Parse(Console.ReadLine());

            Console.Write("Modelo: ");
            string modelo = Console.ReadLine();

            Console.Write("Placa: ");
            string placa = Console.ReadLine();

            Console.Write("Cor: ");
            string cor = Console.ReadLine();

            Console.Write("Ano: ");
            int ano = int.Parse(Console.ReadLine());

            Veiculo veiculo = null;

            switch (tipo)
            {
                case 1:
                    veiculo = new Carro(placa, modelo, cor, ano);
                break;

                case 2:
                    veiculo = new Moto(placa, modelo, cor, ano);
                break;

                case 3:
                    veiculo = new Caminhao(placa, modelo, cor, ano);
                break;

                default:
                    Console.WriteLine("Tipo inválido!");
                break;
            }

            if (veiculo != null)
                locadora.CadastrarVeiculo(veiculo);
        break;

        case 3:
            locadora.ListarClientes();
            Console.Write("Escolha o Id do cliente: ");
            int idCliente = int.Parse(Console.ReadLine());
            Cliente c = locadora.ObterCliente(idCliente);

            locadora.ListarVeiculos();
            Console.Write("Escolha o Id do veículo: ");
            int idVeiculo = int.Parse(Console.ReadLine());
            Veiculo v = locadora.ObterVeiculo(idVeiculo);

            Console.Write("Quantidade de dias: ");
            int dias = int.Parse(Console.ReadLine());

            if (c != null && v != null)
                locadora.RegistrarLocacao(c, v, dias);
            else
                Console.WriteLine("Id inválido!");
            break;

        case 4:
            locadora.ListarClientes();
            break;

        case 5:
            locadora.ListarVeiculos();
            break;

        case 6:
            locadora.ListarLocacoes();
            break;

        case 0:
            Console.WriteLine("Saindo");
            break;

        default:
            Console.WriteLine("Opção inválida!");
            break;
    }

} while (opcao != 0);
