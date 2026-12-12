using System;
using System.Collections.Generic;
using System.Text;

namespace ComputerAssembly
{

    enum ComponentType
    { 
        PowerForComputer = 1,
        ProcessorForComputer,
        GraphicsForComputer

    }



    internal class Computer
    {
        private static int number = 0;
        private int personalNumber;
        private readonly Dictionary<ComponentType, Component> parts = new Dictionary<ComponentType, Component>()
        {
            { ComponentType.PowerForComputer , null },
            { ComponentType.ProcessorForComputer , null },
            { ComponentType.GraphicsForComputer , null }
        };


        public Computer()
        {
            number += 1;
            personalNumber = number;
        }


        public int PersonalNumber
        {
            get { return personalNumber; }
        }


        public Dictionary<ComponentType, Component> Parts
        {
            get { return parts; }
        }


        public bool IsReady()
        {
            var power = this.Parts[ComponentType.PowerForComputer];
            var processor = this.Parts[ComponentType.ProcessorForComputer];
            var graphics = this.Parts[ComponentType.GraphicsForComputer];

            if (power == null || processor == null || graphics == null)
            {
                return false;
            }

            return (power.PowerComponent >= (processor.PowerComponent + graphics.PowerComponent));
        }


        private int TotalPower()
        {
            if (this.Parts[ComponentType.PowerForComputer] != null)
            {
                return (this.Parts[ComponentType.PowerForComputer].PowerComponent);
            }

            return 0;
        }


        private int RemainingPower()
        {
            if (this.Parts[ComponentType.PowerForComputer] != null && this.Parts[ComponentType.ProcessorForComputer] != null &&
            this.Parts[ComponentType.GraphicsForComputer] != null)
            {
                return (this.Parts[ComponentType.PowerForComputer].PowerComponent - (this.Parts[ComponentType.ProcessorForComputer].PowerComponent
                        + this.Parts[ComponentType.GraphicsForComputer].PowerComponent));
            }

            if (this.Parts[ComponentType.PowerForComputer] != null && this.Parts[ComponentType.ProcessorForComputer] != null &&
            this.Parts[ComponentType.GraphicsForComputer] == null)
            {
                return (this.Parts[ComponentType.PowerForComputer].PowerComponent - this.Parts[ComponentType.ProcessorForComputer].PowerComponent);
            }

            if (this.Parts[ComponentType.PowerForComputer] != null && this.Parts[ComponentType.ProcessorForComputer] == null &&
            this.Parts[ComponentType.GraphicsForComputer] != null)
            {
                return (this.Parts[ComponentType.PowerForComputer].PowerComponent - this.Parts[ComponentType.GraphicsForComputer].PowerComponent);
            }

            return TotalPower();
        }


        public StringBuilder OutputAboutReady()
        {
            var ready = new StringBuilder(capacity: 6);

            ready.AppendLine("Компьютер № " + this.PersonalNumber);

            if (IsReady())
            {
                ready.AppendLine($"Энергопотребление : {TotalPower() - RemainingPower()}/{TotalPower()} Вт.");

                ready.AppendLine("Готов к запуску.");
            }
            else
            {
                ready.AppendLine($"Энергопотребление : {TotalPower() - RemainingPower()}/{TotalPower()} Вт.");
                ready.AppendLine("Не готов к запуску.");
            }

            return ready;
        }


        public StringBuilder GetInfo()
        {
            var build_info = new StringBuilder(capacity: 12);
            build_info.AppendLine($"Компьютер №{this.PersonalNumber}");

            var components = new[] { "Блок питания", "Процессор", "Видеокарта" };
            int n = 0;
            foreach (var (type, part) in this.Parts)
            {
                if (part != null)
                {
                    build_info.AppendLine($"{components[n]} : {part.Name}.");
                }
                else
                {
                    build_info.AppendLine($"{components[n]} : Компонент отсутствует.");
                }
                n++;
            }

            bool flag = false;
            if (this.Parts[ComponentType.PowerForComputer] != null)
            {
                build_info.AppendLine($"Мощность блока питания : {this.Parts[ComponentType.PowerForComputer].PowerComponent}.");
                flag = true;
            }
            else
            {
                build_info.AppendLine($"Мощность блока питания : Блок питания в настоящий момент отсутствует.");
            }


            int expenditurePower = 0;
            if (this.Parts[ComponentType.ProcessorForComputer] != null)
            {
                expenditurePower += this.Parts[ComponentType.ProcessorForComputer].PowerComponent;
            }

            if (this.Parts[ComponentType.GraphicsForComputer] != null)
            {
                expenditurePower += this.Parts[ComponentType.GraphicsForComputer].PowerComponent;
            }   


            build_info.AppendLine($"Энергопотребление : {expenditurePower}.");


            if (this.IsReady())
            {
                build_info.AppendLine($"Запас мощности : {this.Parts[ComponentType.PowerForComputer].PowerComponent - expenditurePower}.");
                build_info.AppendLine($"Компьютер № {this.PersonalNumber} готов к запуску.");
            }
            else
            {
                if (flag)
                {
                    build_info.AppendLine($"Запас мощности : {this.Parts[ComponentType.PowerForComputer].PowerComponent - expenditurePower}.");
                }
                else
                {
                    build_info.AppendLine($"Запас мощности : отсутствует блок питания.");
                }
                build_info.AppendLine($"Компьютер № {this.PersonalNumber} не готов к запуску.");
            }

            return build_info;
        }
    }
}
