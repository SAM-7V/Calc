using System;
using System.Collections.Generic;
using System.Text;

namespace ComputerAssembly
{
    internal class Graphics : Component
    {
        public Graphics(string name, int power)
            : base(name, "Видеокарта", power, ComponentType.GraphicsForComputer)
        {

        }
    }
}
