using DocumentsLibrary;
using System;

namespace Lab10App
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var documents = CreateRandomDocuments(12);

            RunPartOne(documents);
            RunPartTwo(documents);
            RunPartThree(documents);
        }

        private static Document[] CreateRandomDocuments(int count)
        {
            var documents = new Document[count];
            for (var i = 0; i < count; i++)
            {
                switch (i % 4)
                {
                    case 0:
                        documents[i] = new Document();
                        break;
                    case 1:
                        documents[i] = new Receipt();
                        break;
                    case 2:
                        documents[i] = new Waybill();
                        break;
                    default:
                        documents[i] = new Check();
                        break;
                }

                documents[i].RandomInit();
            }

            return documents;
        }

        private static void RunPartOne(Document[] documents)
        {
            Console.WriteLine("Часть 1: Виртуальные и невиртуальные методы");
            Console.WriteLine("\nНевиртуальный вызов ShowNonVirtual():");
            foreach (var document in documents)
                document.ShowNonVirtual();

            Console.WriteLine("\nВиртуальный вызов Show():");
            PrintDocuments(documents);
        }

        private static void RunPartTwo(Document[] documents)
        {
            Console.WriteLine("\nЧасть 2: Запросы с RTTI (as, is, typeof)");

            var productName = InputHelper.ReadNonEmptyString("Введите название товара для накладных: ");
            var totalWaybillCost = DocumentQueries.GetTotalWaybillCost(documents, productName);
            Console.WriteLine($"Суммарная стоимость товара \"{productName}\" по накладным: {totalWaybillCost:F2} руб.");

            var minAmount = InputHelper.ReadDouble("Введите минимальную сумму чека: ", 0);
            var checksCount = DocumentQueries.CountChecksAboveAmount(documents, minAmount);
            Console.WriteLine($"Количество чеков на сумму более {minAmount:F2} руб.: {checksCount}");

            var organization = InputHelper.ReadNonEmptyString("Введите название организации для подсчета чеков: ");
            var totalChecksAmount = DocumentQueries.GetTotalChecksAmount(documents, organization);
            Console.WriteLine($"Общая сумма по чекам организации \"{organization}\": {totalChecksAmount:F2} руб.");
        }

        private static void RunPartThree(Document[] documents)
        {
            Console.WriteLine("\nЧасть 3: Интерфейсы, сортировка, поиск и клонирование");

            Console.WriteLine("\nСортировка по году и номеру (IComparable):");
            Array.Sort(documents);
            PrintDocuments(documents);

            var organizationComparer = new SortByOrganization();
            Console.WriteLine("\nСортировка по организации (IComparer):");
            Array.Sort(documents, organizationComparer);
            PrintDocuments(documents);

            var searchOrg = InputHelper.ReadNonEmptyString("\nВведите организацию для бинарного поиска: ");
            var target = new Document(new IdNumber(1), searchOrg, 2024);
            var foundIndex = DocumentQueries.FindBinary(documents, target, organizationComparer);
            if (foundIndex >= 0)
            {
                Console.WriteLine($"Найден элемент с индексом {foundIndex}:");
                documents[foundIndex].Show();
            }
            else
            {
                Console.WriteLine("Документ указанной организации не найден.");
            }

            DemonstrateInitArray();
            DemonstrateCloning();
        }

        private static void DemonstrateInitArray()
        {
            Console.WriteLine("\nМассив IInit (иерархия документов + Employee):");
            IInit[] items =
            {
                new Document(),
                new Receipt(),
                new Waybill(),
                new Check(),
                new Employee()
            };

            foreach (var item in items)
                item.RandomInit();

            Console.WriteLine("Сгенерировано через RandomInit():");
            foreach (var item in items)
                Console.WriteLine(item);

            Console.WriteLine("\nВвод последнего элемента (Employee) через Init():");
            items[items.Length - 1].Init();
            Console.WriteLine("После ввода: " + items[items.Length - 1]);
        }

        private static void DemonstrateCloning()
        {
            Console.WriteLine("\nСравнение ShallowCopy() и Clone():");
            var original = new Check(new IdNumber(100), "Альфа", 2025, "Оплата заказа", 2500, 3);
            var shallowCopy = original.ShallowCopy();
            var deepClone = (Document)original.Clone();

            // Меняем ссылочное поле Id у оригинала, чтобы увидеть разницу
            original.Id.Number = 999;

            Console.WriteLine("Оригинал:           " + original);
            Console.WriteLine("Поверхностная копия: " + shallowCopy);
            Console.WriteLine("Глубокий клон:      " + deepClone);
        }

        private static void PrintDocuments(Document[] documents)
        {
            foreach (var document in documents)
                document.Show();
        }
    }
}