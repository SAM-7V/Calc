using System;
using System.Collections.Generic;
using System.Text;

namespace ComputerAssembly
{
    internal interface IRemoval
    {
        public bool TryRemove(Computer comp, List<Component> warehouse_list, Component part, out string msg);
    }
}
