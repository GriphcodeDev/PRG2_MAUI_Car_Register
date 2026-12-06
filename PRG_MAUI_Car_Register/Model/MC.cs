using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRG_MAUI_Car_Register.Model
{

    internal class MC : Vehicle
    {
        public MC(string registrationNumber)
            : base(registrationNumber)
        {

        }

        public override string GetDescription()
        {
            return $"Motorcykel\t{RegistrationNumber}\t{Manufacturer}\t{Model}";
        }
    }
}
