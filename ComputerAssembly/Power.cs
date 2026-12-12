using System;
using System.Collections.Generic;
using System.Text;

namespace ComputerAssembly
{
    internal class Power : Component
    {
        public Power(string name, int power) 
            : base(name, "Блок питания", power, ComponentType.PowerForComputer)
        {
            
        }

    }
}
