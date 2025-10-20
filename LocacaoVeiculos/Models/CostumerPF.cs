using LocacaoVeiculos.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocacaoVeiculos.Models
{
    public class CostumerPF : Person
    {

        public Guid Id { get; set; } = Guid.NewGuid(); //gerar ID
        public string CNH { get; set; }

        public string CPF { get; set; }
        public CostumerPF(string name, DateOnly birthDate, Contact contact, Address address, string cnh, string cpf) : base(name, birthDate, contact, address)
        {
            this.CNH = cnh;
            this.CPF = cpf;

        }

        public override string ToString()
        {
            return $"{this.Id} \n{base.ToString()} \nCNH: {this.CNH} \nCPF: {this.CPF}";
        }
    }
}
