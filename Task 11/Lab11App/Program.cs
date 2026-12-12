using DocumentsLibrary;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using static DocumentsLibrary.DocumentQueries;
using static Lab11App.InputHelper;

namespace Lab11App;

public static class InputHelper
{
    public static int ReadInt(
        string prompt, int minValue, int maxValue)
    {
        while (true)
        {
            Console.Write(prompt);

            var input = ReadLine();
            var isParsed = int.TryParse(input, out var value);

            if (isParsed && value >= minValue && value <= maxValue)
                return value;

            Console.WriteLine(
                $"Введите целое число от {minValue} до {maxValue}.");
        }
    }

    public static double ReadDouble(string prompt, double minValue)
    {
        while (true)
        {
            Console.Write(prompt);

            var input = ReadLine();
            input = input.Replace(',', '.');

            var isParsed = double.TryParse(
                input,
                NumberStyles.AllowDecimalPoint
                | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out var value);

            if (isParsed && double.IsFinite(value) && value >= minValue)
                return value;

            Console.WriteLine($"Введите число не меньше {minValue}.");
        }
    }

    public static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            var input = ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input;

            Console.WriteLine("Строка не может быть пустой.");
        }
    }

    private static string ReadLine()
    {
        var input = Console.ReadLine();

        if (input == null)
            throw new EndOfStreamException();

        return input.Trim();
    }
}

public static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var table = new Hashtable();
        var documents = new Dictionary<int, Document>();
        FillDocuments(table);
        FillDocuments(documents);

        try
        {
            RunMenu(table, documents);
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Ввод завершён.");
        }
    }

    private static void RunMenu(
        Hashtable table, Dictionary<int, Document> documents)
    {
        while (true)
        {
            Console.WriteLine("\n1. Hashtable");
            Console.WriteLine("2. Dictionary<int, Document>");
            Console.WriteLine("3. Измерить время поиска");
            Console.WriteLine("0. Выход");

            switch (ReadInt("Выбор: ", 0, 3))
            {
                case 1:
                    RunCollectionMenu(table);
                    break;

                case 2:
                    RunCollectionMenu(documents);
                    break;

                case 3:
                    ShowMeasurements();
                    break;

                case 0:
                    return;
            }
        }
    }

    private static void RunCollectionMenu(IDictionary documents)
    {
        while (true)
        {
            Console.WriteLine($"\nДокументов: {documents.Count}");
            Console.WriteLine("1. Показать все документы");
            Console.WriteLine("2. Добавить документ");
            Console.WriteLine("3. Удалить по номеру");
            Console.WriteLine("4. Найти по номеру");
            Console.WriteLine("5. Стоимость товара по накладным");
            Console.WriteLine("6. Количество чеков дороже заданной суммы");
            Console.WriteLine("7. Сумма чеков организации");
            Console.WriteLine("8. Создать и вывести копию коллекции");
            Console.WriteLine("9. Вывести по году и номеру");
            Console.WriteLine("0. Назад");

            switch (ReadInt("Выбор: ", 0, 9))
            {
                case 1:
                    PrintDocuments(documents.Values);
                    break;

                case 2:
                    ReadDocument(documents);
                    break;

                case 3:
                    var isRemoved = RemoveDocument(
                        documents, ReadNumber());

                    Console.WriteLine(isRemoved
                        ? "Документ удалён."
                        : "Документ не найден.");

                    break;

                case 4:
                    var document = FindDocument(
                        documents, ReadNumber());

                    Console.WriteLine(
                        document?.ToString() ?? "Документ не найден.");

                    break;

                case 5:
                    var product = ReadNonEmptyString("Товар: ");

                    Console.WriteLine(
                        $"Стоимость: {GetTotalWaybillCost(documents, product):F2} руб.");

                    break;

                case 6:
                    var amount = ReadDouble("Минимальная сумма: ", 0);

                    Console.WriteLine(
                        $"Чеков: {CountChecksAboveAmount(documents, amount)}");

                    break;

                case 7:
                    var organization = ReadNonEmptyString(
                        "Организация: ");

                    Console.WriteLine(
                        $"Сумма: {GetTotalChecksAmount(documents, organization):F2} руб.");

                    break;

                case 8:
                    var copies = CloneDocuments(documents);

                    Console.WriteLine("Копия коллекции:");
                    PrintDocuments(copies.Values);

                    break;

                case 9:
                    PrintDocuments(SortDocuments(documents));
                    break;

                case 0:
                    return;
            }
        }
    }

    private static int ReadNumber()
    {
        return ReadInt("Номер документа: ", 1, int.MaxValue);
    }

    private static void ReadDocument(IDictionary documents)
    {
        var id = new IdNumber(ReadNumber());

        if (documents.Contains(id.Number))
        {
            Console.WriteLine("Документ с таким номером уже есть.");
            return;
        }

        Console.WriteLine(
            "1. Документ  2. Квитанция  3. Чек  4. Накладная");

        var type = ReadInt("Вид документа: ", 1, 4);
        var organization = ReadNonEmptyString("Организация: ");
        var year = ReadInt("Год: ", 1900, 2100);

        Document document;

        if (type == 1)
            document = new Document(id, organization, year);
        else if (type == 4)
        {
            var product = ReadNonEmptyString("Товар: ");
            var quantity = ReadInt("Количество: ", 1, 100000);
            var price = ReadDouble("Цена за единицу: ", 0);

            document = new Waybill(
                id, organization, year, product, quantity, price);
        }
        else
        {
            var service = ReadNonEmptyString("Услуга: ");
            var amount = ReadDouble("Сумма: ", 0);

            if (type == 2)
                document = new Receipt(
                    id, organization, year, service, amount);
            else
            {
                var register = ReadInt("Номер кассы: ", 1, 999);

                document = new Check(
                    id, organization, year, service, amount, register);
            }
        }

        AddDocument(documents, document);

        Console.WriteLine("Документ добавлен.");
    }

    private static void PrintDocuments(IEnumerable documents)
    {
        var isEmpty = true;

        foreach (Document document in documents)
        {
            Console.WriteLine(document);
            isEmpty = false;
        }

        if (isEmpty)
            Console.WriteLine("Коллекция пуста.");
    }

    private static void ShowMeasurements()
    {
        var collections = new TestCollections();

        Console.WriteLine($"\nНакладных: {collections.Count}. "
            + $"Время в тиках за {TestCollections.Repeats} поисков.");

        PrintResults(collections, "Первая", collections.GetWaybill(0));

        PrintResults(collections, "Средняя",
            collections.GetWaybill(collections.Count / 2));

        PrintResults(collections, "Последняя",
            collections.GetWaybill(collections.Count - 1));

        var missing = new Waybill(new IdNumber(2001),
            "Вектор", 2025, "Кабель", 1001, 50);

        PrintResults(collections, "Отсутствующая", missing);
    }

    private static void PrintResults(
        TestCollections collections, string position, Waybill target)
    {
        Console.WriteLine($"\n{position} накладная (№{target.Id})");

        Console.WriteLine(
            $"{"Способ поиска",-25} {"Найдена",-8} {"Тики",12}");

        foreach (var result in collections.MeasureSearch(target))
        {
            var answer = result.IsFound ? "да" : "нет";

            Console.WriteLine(
                $"{result.Method,-25} {answer,-8} {result.Ticks,12}");
        }
    }
}