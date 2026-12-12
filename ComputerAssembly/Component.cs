using System;
using System.Collections.Generic;
using System.Text;

namespace ComputerAssembly
{
    internal abstract class Component
    {
        private static int iD = 0;
        private int personalID;
        private readonly string name;
        private string type;
        private int power;
        private ComponentType enum_type;


        public Component(string name, string type ,int power, ComponentType enum_type)
        {
            iD += 1;
            this.personalID = iD;
            this.name = name;
            this.power = power;
            this.type = type;
            this.enum_type = enum_type;
        }


        public int PersonalID
        {
            get { return personalID; }
        }


        public string Name
        {
            get { return name; }
        }


        public string Type
        {
            get { return type; }
        }


        public int PowerComponent
        {
            get { return power; }
        }


        public ComponentType EnumType
        {
            get { return enum_type; }
        }
    }
}
