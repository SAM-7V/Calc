using System.ComponentModel.Design;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ComputerAssembly
{
    internal class Program
    {
        static void WarehouseInfo(List<Component> warehouse)
        {
            Console.WriteLine(" = = = = = СКЛАД = = = = = ");

            foreach (var part in warehouse)
            {
                Console.WriteLine($"{part.PersonalID}. {part.Name} | {part.Type} | мощность : {part.PowerComponent}");
            }
        }


        static void InfoAboutComputer(Dictionary<int, Computer> devices)
        {
            foreach (var comp in devices)
            {
                Console.WriteLine(comp.Value.GetInfo().ToString());
            }
        }


        static string Instal(Dictionary<int, Computer> devices, List<Component> warehouse, ClassicInstaller classicInstaler)
        {
            if (warehouse.Count != 0)
            {
                Console.Write("Выберите компьютер : ");
                string compChoiсe = Console.ReadLine();

                Console.Write("Введите ID комплектующего : ");
                string partChoiсe = Console.ReadLine();

                if (int.TryParse(compChoiсe, out int input_numComp) && int.TryParse(partChoiсe, out int input_partId))
                {
                    if (devices.TryGetValue(input_numComp, out Computer? comp))
                    {
                        bool flag = false;

                        foreach (var part in warehouse)
                        {
                            if (input_partId == part.PersonalID)
                            {
                                flag = true;

                                classicInstaler.TryInstall(comp, warehouse, part, out string msg);
                                return ($"{msg}");
                            }
                        }
                        if (flag == false)
                        {
                            return MsgAboutError("Комплектующее с таким ID не найдено на складе");
                        }
                    }
                    else
                    {
                        return MsgAboutError("Компьютера с таким номером не существует");
                    }
                }
                else
                {
                    return MsgAboutError();
                }
            }
            else
            {
                return ("Склад пуст");
            }

            return String.Empty;
        }


        static string Remove(Dictionary<int, Computer> devices, List<Component> warehouse, ClassicRemoval classicRemoval)
        {
            Console.Write("Выберите компьютер : ");
            string compChoise = Console.ReadLine();

            var slots = new[] { ComponentType.PowerForComputer, ComponentType.ProcessorForComputer, ComponentType.GraphicsForComputer };

            if (int.TryParse(compChoise, out int compNum))
            {
                if (devices.TryGetValue(compNum, out Computer comp))
                {
                    for (int i = 0; i < slots.Length; i++)
                    {
                        var slot = comp.Parts[slots[i]];

                        if (slot != null)
                        {
                            Console.WriteLine($"{i + 1} - {slot.Name}.");
                        }
                        else
                        {
                            Console.WriteLine($"{i + 1} - слот пуст.");
                        }
                    }

                    Console.Write("Выберите слот : ");
                    string partChoice = Console.ReadLine();

                    if (int.TryParse(partChoice, out int input_partNum))
                    {
                        if (0 <= (input_partNum - 1) && (input_partNum - 1) < slots.Length)
                        {
                            classicRemoval.TryRemove(comp, warehouse, comp.Parts[slots[input_partNum - 1]], out string msg);
                            return msg;
                        }
                        else
                        {
                            return MsgAboutError("Детали с таким номером не существует");
                        }

                    }
                    else
                    {
                        return MsgAboutError();
                    }

                }
                else
                {
                    return MsgAboutError("Компьютера с таким номером не существует.");
                }
            }
            else
            {
                return MsgAboutError();
            }

            return String.Empty;
        }


        static void CountReadyComp(Dictionary<int, Computer> devices)
        {
            int count_readyComp = 0;
            foreach (var dev in devices)
            {
                Console.WriteLine(dev.Value.OutputAboutReady().ToString());
                if (dev.Value.IsReady())
                {
                    count_readyComp++;
                }
            }
            Console.WriteLine();
            Console.WriteLine($"К работе готовы {count_readyComp}/{devices.Count} компьютеров.");
        }


        static string MsgAboutError(string? msg = null)
        {
            if (string.IsNullOrWhiteSpace(msg))
            {
                return ($"Ошибка! Некорректный ввод.");
            }

            return ($"Ошибка! {msg}.");
        }


        static void Main(string[] args)
        {
            Component powerA = new Power("Power 300", 300);
            Component powerB = new Power("Power 500", 500);
            Component processorA = new Processor("Processor A", 100);
            Component processorB = new Processor("Processor B", 140);
            Component graphicsA = new Graphics("Graphics A", 150);
            Component grafhicsB = new Graphics("Graphics B",  250);

            ClassicInstaller classicInstaller = new ClassicInstaller();
            ClassicRemoval classicRemoval = new ClassicRemoval();

            var warehouse = new List<Component>()
            { powerA, powerB, processorA, processorB, graphicsA, grafhicsB };

            var compNumbOne = new Computer();
            var compNumbTwo = new Computer();
            var devices = new Dictionary<int, Computer>()
            {
                { compNumbOne.PersonalNumber, compNumbOne },
                { compNumbTwo.PersonalNumber, compNumbTwo }
            };

            var instraction = new StringBuilder(12);
            instraction.AppendLine(" = = = = = = = СБОРКА КОМПЬЮТЕРОВ = = = = = = = ");
            instraction.AppendLine();
            instraction.AppendLine("1 - Просмореть склад.");
            instraction.AppendLine("2 - Просмотреть компьютеры.");
            instraction.AppendLine("3 - установить комплектующее.");
            instraction.AppendLine("4 - Снять комплектующее.");
            instraction.AppendLine("5 - Проверить готовность компьютеров.");
            instraction.AppendLine("'Quit' - Завершение программы.");

            Console.WriteLine(instraction.ToString());

            while (true)
            {
                Console.WriteLine();
                Console.Write("Команда : ");
                string actionChoise = Console.ReadLine();
                Console.WriteLine();

                if (string.IsNullOrWhiteSpace(actionChoise))
                {
                    Console.WriteLine("Вы не ввели действие!");
                    continue;
                }

                if (actionChoise.Equals("quit", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                switch (actionChoise)
                {

                    case "1":
                        {
                            WarehouseInfo(warehouse);

                            break;
                        }


                    case "2":
                        {
                            InfoAboutComputer(devices);

                            break;
                        }


                    case "3":
                        {
                            Console.WriteLine(Instal(devices, warehouse, classicInstaller));

                            break;
                        }


                    case "4":
                        {
                            Console.WriteLine(Remove(devices, warehouse, classicRemoval));

                            break;
                        }


                    case "5":
                        {
                            CountReadyComp(devices);

                            break;
                        }


                    default:
                        {
                            Console.WriteLine(MsgAboutError("Операция '" + actionChoise + "' не распознана."));

                            break;
                        }
                }
            }
        }
    }
}
