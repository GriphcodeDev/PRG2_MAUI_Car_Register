using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRG_MAUI_Car_Register.Model
{

    internal class Truck : Vehicle
    {
        public Truck(string registrationNumber)
            : base(registrationNumber)
        {

        }

        public override string GetDescription()
        {
            return $"Lastbil\t{RegistrationNumber}\t{Manufacturer}\t{Model}";
        }
    }
}
