using LocacaoVeiculos.Abstract;
using LocacaoVeiculos.Enumerators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocacaoVeiculos.Models
{
    public class Car : Vehicle
    {
        private bool ManualGearBox {  get; set; }   

        private int NumberOfPassengers { get; set; }
        public Car(string model, string brand, string licensePlate, Kind kind, string color,
            int year,double dailyCost, bool gearBox, int passengers)
            : base(model, brand, licensePlate, kind, color, year,dailyCost)
        {
            this.ManualGearBox = gearBox;
            this.NumberOfPassengers = passengers;
        }
    }
}
