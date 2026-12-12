using System;
using System.Collections.Generic;
using System.Text;

namespace ComputerAssembly
{
    internal class ClassicRemoval : IRemoval
    {
        public bool TryRemove(Computer comp, List<Component> warehouse_list, Component rem_part, out string msg)
        {
            if(rem_part == null)
            {
                msg = "Слот пуст.";
                return false;
            }


            switch (rem_part.EnumType)
            {
                case (ComponentType.PowerForComputer):
                    {
                        if ((comp.Parts[ComponentType.ProcessorForComputer] != null) || (comp.Parts[ComponentType.GraphicsForComputer] != null))
                        {
                            msg = "Нельзя снять блок питания пока установлены другие комплектующие";
                            return false;
                        }

                         warehouse_list.Add(comp.Parts[ComponentType.PowerForComputer]);
                         msg = $"Блок питания '{comp.Parts[ComponentType.PowerForComputer].Name}' успешно снят и отправлен на склад.";
                         comp.Parts[ComponentType.PowerForComputer] = null;
                         return true;
                            
                    }


                case (ComponentType.ProcessorForComputer):
                    {
                        warehouse_list.Add(comp.Parts[ComponentType.ProcessorForComputer]);
                        msg = $"Процессор '{comp.Parts[ComponentType.ProcessorForComputer].Name}' успешно снят и отправлен на склад.";
                        comp.Parts[ComponentType.ProcessorForComputer] = null;
                        return true;
                    }


                case (ComponentType.GraphicsForComputer):
                    {
                        warehouse_list.Add(comp.Parts[ComponentType.GraphicsForComputer]);
                        msg = $"Видеокарта '{comp.Parts[ComponentType.GraphicsForComputer].Name}' успешно снята и отправлена на склад.";
                        comp.Parts[ComponentType.GraphicsForComputer] = null;
                        return true;
                    }


                default:
                    {
                        msg = "Неизвестный компонент";
                        return false;
                    }
            }
        }
    }
}
