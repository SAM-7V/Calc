using System;
using System.Collections.Generic;
using System.Text;

namespace ComputerAssembly
{
    internal interface IInstaller
    {
        public bool TryInstall(Computer comp, List<Component> warehouse_list, Component new_part, out string msg);
    }
}
