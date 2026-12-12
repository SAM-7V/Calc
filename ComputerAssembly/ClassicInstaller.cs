using System;
using System.Collections.Generic;
using System.Text;

namespace ComputerAssembly
{
    internal class ClassicInstaller : IInstaller
    {
        private bool TryReplace(Computer comp, List<Component> warehouse, Component newPart, ComponentType typePart, out string msg)
        {
            var power = comp.Parts[ComponentType.PowerForComputer];
            if (power == null && typePart != ComponentType.PowerForComputer)
            {
                msg = ($"Невозможно установть '{newPart.Name}' из-за отсутствия блока питания");
                return false;
            }

            if (typePart != ComponentType.PowerForComputer)
            {
                var otherType = (typePart == ComponentType.ProcessorForComputer) ? ComponentType.GraphicsForComputer : ComponentType.ProcessorForComputer;
                var otherPart = comp.Parts[otherType];
                var totalExpenditure = newPart.PowerComponent + (otherPart?.PowerComponent ?? 0);
                
                if (totalExpenditure > power.PowerComponent)
                {
                    msg = ($"Установка '{newPart.Name}' невозможна из-за превышения доступной мощности");
                    return false;
                }
            }

            var oldPart = comp.Parts[typePart];
            warehouse.Remove(newPart);
            if (oldPart != null)
            {
                warehouse.Add(oldPart);
            }
            comp.Parts[typePart] = newPart;

            msg = (oldPart == null) ? $"'{newPart.Name}' успешно установлен." : $"'{newPart.Name}' успешно установлен.\n'{oldPart.Name}' отправлен на склад.";
            return true;
        }



        public  bool TryInstall(Computer comp, List<Component> warehouse_list, Component newPart, out string msg)
        {
            if (newPart == null)
            {
                msg = "Ошибка!";
                return false;
            }

            return TryReplace(comp, warehouse_list, newPart, newPart.EnumType, out msg);

            //switch (newPart.EnumType)
            //{
            //    case (ComponentType.PowerForComputer):
            //        {
            //            if (comp.Parts[ComponentType.PowerForComputer] != null)
            //            {
            //                var builder_msg = new StringBuilder();

            //                builder_msg.AppendLine($"{newPart.Name} успешно установлен.");
            //                builder_msg.AppendLine($"{comp.Parts[ComponentType.PowerForComputer].Name} отправлен на склад.");

            //                warehouse_list.Remove(newPart);
            //                warehouse_list.Add(comp.Parts[ComponentType.PowerForComputer]);
            //                comp.Parts[ComponentType.PowerForComputer] = newPart;

            //                msg = builder_msg.ToString();
            //                return true;
            //            }

            //            warehouse_list.Remove(newPart);
            //            comp.Parts[ComponentType.PowerForComputer] = newPart;

            //            msg = $"{newPart.Name} успешно установлен.";
            //            return true;
            //        }


            //    case (ComponentType.ProcessorForComputer):
            //        {
            //            //if (comp.Parts[ComponentType.PowerForComputer] != null)
            //            //{
            //            //    if (comp.Parts[ComponentType.ProcessorForComputer] != null)
            //            //    {
            //            //        var builder_msg = new StringBuilder();

            //            //        if (comp.Parts[ComponentType.GraphicsForComputer] != null)
            //            //        {
            //            //            if ((new_part.PowerComponent + comp.Parts[ComponentType.GraphicsForComputer].PowerComponent) 
            //            //                <= comp.Parts[ComponentType.PowerForComputer].PowerComponent)
            //            //            {
            //            //                builder_msg.AppendLine($"{new_part.Name} успешно установлен.");
            //            //                builder_msg.AppendLine($"{comp.Parts[ComponentType.ProcessorForComputer].Name} отправлен на склад.");
            //            //                warehouse_list.Remove(new_part);
            //            //                warehouse_list.Add(comp.Parts[ComponentType.ProcessorForComputer]);
            //            //                comp.Parts[ComponentType.ProcessorForComputer] = new_part;

            //            //                msg = builder_msg.ToString();
            //            //                return true;
            //            //            }
            //            //            else
            //            //            {
            //            //                msg = $"Установка '{new_part.Name}' невозможна из-за превышения доступной мощности";
            //            //                return false;
            //            //            }
            //            //        }
            //            //        else
            //            //        {
            //            //            builder_msg.AppendLine($"{new_part.Name} успешно установлен.");
            //            //            builder_msg.AppendLine($"{comp.Parts[ComponentType.ProcessorForComputer].Name} отправлен на склад.");
            //            //            warehouse_list.Remove(new_part);
            //            //            warehouse_list.Add(comp.Parts[ComponentType.ProcessorForComputer]);
            //            //            comp.Parts[ComponentType.ProcessorForComputer] = new_part;

            //            //            msg = builder_msg.ToString();
            //            //            return true;
            //            //        }

            //            //    }
            //            //    else
            //            //    {
            //            //        var builder_msg = new StringBuilder();

            //            //        if (comp.Parts[ComponentType.GraphicsForComputer] != null)
            //            //        {
            //            //            if ((new_part.PowerComponent + comp.Parts[ComponentType.GraphicsForComputer].PowerComponent) 
            //            //                <= comp.Parts[ComponentType.PowerForComputer].PowerComponent)
            //            //            {
            //            //                builder_msg.AppendLine($"{new_part.Name} успешно установлен.");
            //            //                warehouse_list.Remove(new_part);
            //            //                comp.Parts[ComponentType.ProcessorForComputer] = new_part;

            //            //                msg = builder_msg.ToString();
            //            //                return true;
            //            //            }
            //            //            else
            //            //            {
            //            //                msg = $"Установка '{new_part.Name}' невозможна из-за превышения доступной мощности";
            //            //                return false;
            //            //            }
            //            //        }
            //            //        else
            //            //        {
            //            //            warehouse_list.Remove(new_part);
            //            //            comp.Parts[ComponentType.ProcessorForComputer] = new_part;
            //            //            msg = $"{new_part.Name} успешно установлен.";
            //            //            return true;
            //            //        }
            //            //    }
            //            //}
            //            //else
            //            //{
            //            //    msg = $"Установка '{new_part.Name}' невозможна из-за отсутствия блока питания";
            //            //    return false;
            //            //}
            //            TryReplace(comp, warehouse_list, newPart, newPart.EnumType, out msg);
            //        }


            //    case (ComponentType.GraphicsForComputer):
            //        {
            //            TryReplace(comp, warehouse_list, newPart, newPart.EnumType, out msg);
            //            //if (comp.Parts[ComponentType.PowerForComputer] != null)
            //            //{
            //            //    if (comp.Parts[ComponentType.GraphicsForComputer] != null)
            //            //    {
            //            //        var builder_msg = new StringBuilder();

            //            //        if (comp.Parts[ComponentType.ProcessorForComputer] != null)
            //            //        {
            //            //            if ((newPart.PowerComponent + comp.Parts[ComponentType.ProcessorForComputer].PowerComponent) 
            //            //                <= comp.Parts[ComponentType.PowerForComputer].PowerComponent)
            //            //            {
            //            //                builder_msg.AppendLine($"{newPart.Name} успешно установлен.");
            //            //                builder_msg.AppendLine($"{comp.Parts[ComponentType.GraphicsForComputer].Name} отправлен на склад.");
            //            //                warehouse_list.Remove(newPart);
            //            //                warehouse_list.Add(comp.Parts[ComponentType.GraphicsForComputer]);
            //            //                comp.Parts[ComponentType.GraphicsForComputer] = newPart;

            //            //                msg = builder_msg.ToString();
            //            //                return true;
            //            //            }
            //            //            else
            //            //            {
            //            //                msg = $"Установка '{newPart.Name}' невозможна из-за превышения доступной мощности";
            //            //                return false;
            //            //            }
            //            //        }
            //            //        else
            //            //        {
            //            //            builder_msg.AppendLine($"{newPart.Name} успешно установлен.");
            //            //            builder_msg.AppendLine($"{comp.Parts[ComponentType.GraphicsForComputer].Name} отправлен на склад.");
            //            //            warehouse_list.Remove(newPart);
            //            //            warehouse_list.Add(comp.Parts[ComponentType.GraphicsForComputer]);
            //            //            comp.Parts[ComponentType.GraphicsForComputer] = newPart;

            //            //            msg = builder_msg.ToString();
            //            //            return true;
            //            //        }
            //            //    }
            //            //    else
            //            //    {
            //            //        var builder_msg = new StringBuilder();

            //            //        if (comp.Parts[ComponentType.ProcessorForComputer] != null)
            //            //        {
            //            //            if ((newPart.PowerComponent + comp.Parts[ComponentType.ProcessorForComputer].PowerComponent) 
            //            //                <= comp.Parts[ComponentType.PowerForComputer].PowerComponent)
            //            //            {
            //            //                builder_msg.AppendLine($"{newPart.Name} успешно установлен.");
            //            //                warehouse_list.Remove(newPart);
            //            //                comp.Parts[ComponentType.GraphicsForComputer] = newPart;

            //            //                msg = builder_msg.ToString();
            //            //                return true;
            //            //            }
            //            //            else
            //            //            {
            //            //                msg = $"Установка '{newPart.Name}' невозможна из-за превышения доступной мощности";
            //            //                return false;
            //            //            }
            //            //        }
            //            //        else
            //            //        {
            //            //            warehouse_list.Remove(newPart);
            //            //            comp.Parts[ComponentType.GraphicsForComputer] = newPart;
            //            //            msg = $"{newPart.Name} успешно установлен.";
            //            //            return true;
            //            //        }
            //            //    }
            //            //}
            //            //else
            //            //{
            //            //    msg = $"Установка '{newPart.Name}' невозможна из-за отсутствия блока питания";
            //            //    return false;
            //            //}
            //        }

            //    default:
            //        {
            //            msg = "Неизвестный компонент";
            //            return false;
            //        }
            //}
        }
    }
}
