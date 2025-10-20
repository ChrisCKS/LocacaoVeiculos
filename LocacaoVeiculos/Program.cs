using LocacaoVeiculos;
using LocacaoVeiculos.Models;
using LocacaoVeiculos.Entities;
using LocacaoVeiculos.Abstract;
using System.Reflection.Metadata;

RentalCompany rentalCompany = new RentalCompany();

List<string> mainOptions = new List<string>()
{
    "Menu Clientes",
    "Menu Veículos",
    "Menu Locações",
    "Sair"
};

List<string> customerOptions = new List<string>()
{
    "Cadastrar Cliente",
    "Listar Cliente",
    "Atualizar Cliente",
    "Remover Cliente",
    "Voltar ao menu principal"
};

List<string> vehiclesOptions = new List<string>()
{
    "Cadastrar Veiculo",
    "Listar Veiculo",
    "Atualizar Veiculo",
    "Remover Veiculo",
    "Voltar ao menu principal"
};

List<string> rentalsOptions = new List<string>()
{
     "Cadastrar Locação",
    "Listar Locações",
    "Atualizar Locação",
    "Remover Locação",
    "Voltar ao menu principal"
};

void CreateCustomer()
{
    Console.WriteLine("Informe o nome do cliente:");
    string name = Console.ReadLine() ?? "";
    Console.WriteLine("Informe a data de nascimento do cliente:");
    DateOnly birthDate = DateOnly.Parse(Console.ReadLine() ?? "");
    Console.WriteLine("Informe o email do cliente:");
    string email = Console.ReadLine() ?? "";
    Console.WriteLine("Informe o logradouro do cliente: ");
    string street = Console.ReadLine() ?? "";
    Console.WriteLine("Informe o número do endereço do cliente: ");
    string number = Console.ReadLine() ?? "";
    Console.WriteLine("Informe o complemento do endereço do cliente: ");
    string complement = Console.ReadLine() ?? "";
    Console.WriteLine("Informe o bairro do cliente: ");
    string neighborhood = Console.ReadLine() ?? "";
    Console.WriteLine("Informe a cidade do cliente: ");
    string city = Console.ReadLine() ?? "";
    Console.WriteLine("Informe o estado do cliente: ");
    string state = Console.ReadLine() ?? "";
    Console.WriteLine("Informe o CEP do cliente: ");
    string zipCode = Console.ReadLine() ?? "";

    var contact = new Contact(email, null);
    var address = new Address(street, int.Parse(number), neighborhood, zipCode, complement, city, state, "BR");

    Console.WriteLine("Qual tipo de cliente está cadastrando? (1 para PF, 2 para PJ)");
    int customerType = int.Parse(Console.ReadLine() ?? "1");
    if (customerType == 1)
    {
        Console.WriteLine("Informe o numero da CNH");
        string cnh = Console.ReadLine() ?? "";
        Console.WriteLine("Informe o numero do CPF");
        string cpf = Console.ReadLine() ?? "";
        var customer = new CostumerPF(name, birthDate, contact, address, cnh, cpf);
        rentalCompany.Customers.Add(customer);
    }
    else 
    {
        Console.WriteLine("Informe CNPJ da empresa: ");
        string cnh = Console.ReadLine() ?? "";
        Console.WriteLine("Informe o numero do CPF");
        string cnpj = Console.ReadLine() ?? "";
        var customer = new CostumerPJ (name, birthDate, contact, address , cnpj);
        rentalCompany.Customers.Add(customer);
    }
}

Person FindCustomerByName(string name)
{
    return rentalCompany.Customers.Find(c => c.GetName() == name);
}

void DeleteCustomer()
{
    Console.WriteLine("Informe o nome do cliente a ser removido: ");
    string name = Console.ReadLine() ?? "";
    var customer = FindCustomerByName(name);
    if(customer is not null)
    {
        rentalCompany.Customers.Remove(customer);
        Console.WriteLine("Cliente removido com sucesso");
    }
    else
    {
        Console.WriteLine("Cliente não encontrado.");
    }
}

Person Updatephone()
{
    Console.WriteLine("Infome o nome do cliente a ser atualizado: ");
    string name = Console.ReadLine() ??"";
    var customer = FindCustomerByName (name);
    if(customer is not null)
    {
        Console.WriteLine("Informe o telefone do cliente: ");
        string phone = Console.ReadLine()??"";
        customer.setContactPhone(phone);
        Console.WriteLine("Telefone atualizado com sucesso");
    }
    else
    {
        Console.WriteLine("Cliente não encontrado.");
    }
    return customer;
}

void ListCustomers() 
{
    Console.WriteLine("=== Lista de Clientes ===");
    foreach(var customer in rentalCompany.Customers)
    {
        Console.WriteLine(customer.ToString());
    }
}

void CustomerMenu(int option)
{
    switch (option)
    {
        case 1:
            CreateCustomer();
        break;
        case 2:
            ListCustomers();
        break;
        case 3:
            Console.WriteLine(Updatephone());
            break;
        case 4:
            DeleteCustomer();
        break;

    }

}

do
{
    int mainChoice = Menu.Display("===Menu Principal ===", mainOptions);

    switch (mainChoice)
    {
        case 1:
            int customerChoice = Menu.Display("===Menu Clientes ===", customerOptions);
           CustomerMenu(customerChoice);
        break;

        case 2:
            int vehicleChoice = Menu.Display("===Menu Veiculos ===", vehiclesOptions);
        break;

        case 3:
            int rentalChoice = Menu.Display("===Menu Locações ===", rentalsOptions);
        break;

        case 4:
            Console.WriteLine("Saindo do programa");
        break;

        default:
            break;
    }
}while(true);


