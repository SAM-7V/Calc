using System;
using System.Collections.Generic;
using System.Text;

namespace ComputerAssembly
{
    internal class Processor : Component
    {
        public Processor(string name, int power)
            : base(name, "Процессор", power, ComponentType.ProcessorForComputer)
        {

        }
    }
}
