#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace DocumentsLibrary;

public class IdNumber
{
    private int number;

    public int Number
    {
        get => number;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Номер документа должен быть больше нуля.");

            number = value;
        }
    }

    public IdNumber()
    {
        Number = 1;
    }

    public IdNumber(int number)
    {
        Number = number;
    }

    public IdNumber(IdNumber other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other));

        Number = other.Number;
    }

    public override bool Equals(object obj)
    {
        var other = obj as IdNumber;

        if (other == null)
            return false;

        return Number == other.Number;
    }

    public override int GetHashCode()
    {
        return Number.GetHashCode();
    }

    public override string ToString()
    {
        return Number.ToString();
    }
}

public class Document : IComparable, ICloneable
{
    private IdNumber id;
    private string organization;
    private int year;

    public IdNumber Id
    {
        get => id;
        set
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value));

            id = value;
        }
    }

    public string Organization
    {
        get => organization;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Название организации не может быть пустым.",
                    nameof(value));

            organization = value;
        }
    }

    public int Year
    {
        get => year;
        set
        {
            if (value < 1900 || value > 2100)
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Год должен быть в диапазоне 1900-2100.");

            year = value;
        }
    }

    public Document()
    {
        Id = new IdNumber(1);
        Organization = "Не указана";
        Year = 2024;
    }

    public Document(IdNumber id, string organization, int year)
    {
        Id = new IdNumber(id);
        Organization = organization;
        Year = year;
    }

    public Document(Document other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other));

        Id = new IdNumber(other.Id);
        Organization = other.Organization;
        Year = other.Year;
    }

    public virtual object Clone()
    {
        return new Document(this);
    }

    public int CompareTo(object obj)
    {
        if (obj == null)
            return 1;

        var other = obj as Document;

        if (other == null)
            throw new ArgumentException(
                "Объект не является документом.", nameof(obj));

        var yearComparison = Year.CompareTo(other.Year);

        if (yearComparison != 0)
            return yearComparison;

        var numberComparison = Id.Number.CompareTo(other.Id.Number);

        if (numberComparison != 0)
            return numberComparison;

        return string.CompareOrdinal(Organization, other.Organization);
    }

    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
            return false;

        var other = (Document)obj;

        return Id.Equals(other.Id)
            && Organization == other.Organization
            && Year == other.Year;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            var hash = 17;
            hash = hash * 23 + Id.GetHashCode();
            hash = hash * 23 + Organization.GetHashCode();
            hash = hash * 23 + Year.GetHashCode();

            return hash;
        }
    }

    public override string ToString()
    {
        return $"Документ №{Id}, организация: {Organization}, год: {Year}";
    }
}

public class Receipt : Document
{
    private string serviceName;
    private double amount;

    public string ServiceName
    {
        get => serviceName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Название услуги не может быть пустым.",
                    nameof(value));

            serviceName = value;
        }
    }

    public double Amount
    {
        get => amount;
        set
        {
            if (!double.IsFinite(value) || value < 0)
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Сумма не может быть отрицательной.");

            amount = Math.Round(value, 2);
        }
    }

    public Receipt()
        : base()
    {
        ServiceName = "Услуга";
        Amount = 0;
    }

    public Receipt(IdNumber id, string organization, int year,
        string serviceName, double amount)
        : base(id, organization, year)
    {
        ServiceName = serviceName;
        Amount = amount;
    }

    public Receipt(Receipt other)
        : base(other)
    {
        ServiceName = other.ServiceName;
        Amount = other.Amount;
    }

    public override object Clone()
    {
        return new Receipt(this);
    }

    public override bool Equals(object obj)
    {
        if (!base.Equals(obj))
            return false;

        var other = (Receipt)obj;

        return ServiceName == other.ServiceName
            && Amount == other.Amount;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            var hash = base.GetHashCode();
            hash = hash * 23 + ServiceName.GetHashCode();
            hash = hash * 23 + Amount.GetHashCode();

            return hash;
        }
    }

    public override string ToString()
    {
        return $"Квитанция №{Id}, организация: {Organization}, год: {Year}, "
            + $"услуга: {ServiceName}, сумма: {Amount:F2} руб.";
    }
}

public class Check : Receipt
{
    private int cashRegisterNumber;

    public int CashRegisterNumber
    {
        get => cashRegisterNumber;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Номер кассы должен быть больше нуля.");

            cashRegisterNumber = value;
        }
    }

    public Check()
        : base()
    {
        CashRegisterNumber = 1;
    }

    public Check(
        IdNumber id,
        string organization,
        int year,
        string serviceName,
        double amount,
        int cashRegisterNumber)
        : base(id, organization, year, serviceName, amount)
    {
        CashRegisterNumber = cashRegisterNumber;
    }

    public Check(Check other)
        : base(other)
    {
        CashRegisterNumber = other.CashRegisterNumber;
    }

    public override object Clone()
    {
        return new Check(this);
    }

    public override bool Equals(object obj)
    {
        if (!base.Equals(obj))
            return false;

        var other = (Check)obj;

        return CashRegisterNumber == other.CashRegisterNumber;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            return base.GetHashCode() * 23
                + CashRegisterNumber.GetHashCode();
        }
    }

    public override string ToString()
    {
        return $"Чек №{Id}, организация: {Organization}, год: {Year}, "
            + $"позиция: {ServiceName}, сумма: {Amount:F2} руб., "
            + $"касса №{CashRegisterNumber}";
    }
}

public class Waybill : Document
{
    private string productName;
    private int quantity;
    private double unitPrice;

    public string ProductName
    {
        get => productName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Наименование товара не может быть пустым.",
                    nameof(value));

            productName = value;
        }
    }

    public int Quantity
    {
        get => quantity;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Количество должно быть больше нуля.");

            quantity = value;
        }
    }

    public double UnitPrice
    {
        get => unitPrice;
        set
        {
            if (!double.IsFinite(value) || value < 0)
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Цена не может быть отрицательной.");

            unitPrice = Math.Round(value, 2);
        }
    }

    public Document BaseDocument => new Document(this);

    public double TotalCost => Math.Round(Quantity * UnitPrice, 2);

    public Waybill()
        : base()
    {
        ProductName = "Товар";
        Quantity = 1;
        UnitPrice = 0;
    }

    public Waybill(
        IdNumber id,
        string organization,
        int year,
        string productName,
        int quantity,
        double unitPrice)
        : base(id, organization, year)
    {
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public Waybill(Waybill other)
        : base(other)
    {
        ProductName = other.ProductName;
        Quantity = other.Quantity;
        UnitPrice = other.UnitPrice;
    }

    public override object Clone()
    {
        return new Waybill(this);
    }

    public override bool Equals(object obj)
    {
        if (!base.Equals(obj))
            return false;

        var other = (Waybill)obj;

        return ProductName == other.ProductName
            && Quantity == other.Quantity
            && UnitPrice == other.UnitPrice;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            var hash = base.GetHashCode();
            hash = hash * 23 + ProductName.GetHashCode();
            hash = hash * 23 + Quantity.GetHashCode();
            hash = hash * 23 + UnitPrice.GetHashCode();

            return hash;
        }
    }

    public override string ToString()
    {
        return $"Накладная №{Id}, организация: {Organization}, год: {Year}, "
            + $"товар: {ProductName}, кол-во: {Quantity}, "
            + $"цена: {UnitPrice:F2}, итого: {TotalCost:F2} руб.";
    }
}

public static class DocumentQueries
{
    public static void FillDocuments(IDictionary documents)
    {
        AddDocument(documents, new Document(
            new IdNumber(1), "Вектор", 2025));

        AddDocument(documents, new Receipt(
            new IdNumber(2), "Альфа", 2024, "Ремонт", 900));

        AddDocument(documents, new Check(
            new IdNumber(3), "Вектор", 2026, "Доставка", 500, 1));

        AddDocument(documents, new Check(
            new IdNumber(4), "Вектор", 2025, "Ремонт", 1200, 2));

        AddDocument(documents, new Waybill(
            new IdNumber(5), "Альфа", 2024, "Кабель", 10, 45.5));

        AddDocument(documents, new Waybill(
            new IdNumber(6), "Вектор", 2025, "Кабель", 5, 50));
    }

    public static bool AddDocument(
        IDictionary documents, Document document)
    {
        var number = document.Id.Number;

        if (documents.Contains(number))
            return false;

        documents.Add(number, document);

        return true;
    }

    public static bool RemoveDocument(
        IDictionary documents, int number)
    {
        if (!documents.Contains(number))
            return false;

        documents.Remove(number);

        return true;
    }

    public static Document FindDocument(
        IDictionary documents, int number)
    {
        return (Document)documents[number];
    }

    public static IDictionary CloneDocuments(IDictionary documents)
    {
        IDictionary copies;

        if (documents is Hashtable)
            copies = new Hashtable();
        else
            copies = new Dictionary<int, Document>();

        foreach (Document document in documents.Values)
            AddDocument(copies, (Document)document.Clone());

        return copies;
    }

    public static List<Document> SortDocuments(IDictionary documents)
    {
        // Хеш-таблицы не сохраняют порядок сортировки.
        var sortedDocuments = new List<Document>();

        foreach (Document document in documents.Values)
            sortedDocuments.Add(document);

        sortedDocuments.Sort();

        return sortedDocuments;
    }

    public static double GetTotalWaybillCost(
        IDictionary documents, string productName)
    {
        var totalCost = 0.0;

        foreach (Document document in documents.Values)
        {
            if (document is Waybill waybill
                && string.Equals(waybill.ProductName, productName,
                    StringComparison.OrdinalIgnoreCase))
            {
                totalCost += waybill.TotalCost;
            }
        }

        return Math.Round(totalCost, 2);
    }

    public static int CountChecksAboveAmount(
        IDictionary documents, double minAmount)
    {
        var count = 0;

        foreach (Document document in documents.Values)
        {
            if (document is Check check && check.Amount > minAmount)
                count++;
        }

        return count;
    }

    public static double GetTotalChecksAmount(
        IDictionary documents, string organization)
    {
        var totalAmount = 0.0;

        foreach (Document document in documents.Values)
        {
            if (document is Check check
                && string.Equals(check.Organization, organization,
                    StringComparison.OrdinalIgnoreCase))
            {
                totalAmount += check.Amount;
            }
        }

        return Math.Round(totalAmount, 2);
    }
}

public class TestCollections
{
    public const int Repeats = 1000;

    private readonly List<Waybill> waybills =
        new List<Waybill>();

    private readonly List<string> descriptions =
        new List<string>();

    private readonly SortedDictionary<Document, Waybill> documents =
        new SortedDictionary<Document, Waybill>();

    private readonly SortedDictionary<string, Waybill> textKeys =
        new SortedDictionary<string, Waybill>(StringComparer.Ordinal);

    public int Count => waybills.Count;

    public TestCollections(int count = 1000)
    {
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        for (var i = 0; i < count; i++)
        {
            var id = new IdNumber(1001 + i);

            AddWaybill(new Waybill(
                id, "Вектор", 2025, "Кабель", i + 1, 50));
        }
    }

    public bool AddWaybill(Waybill waybill)
    {
        var key = waybill.BaseDocument;

        if (documents.ContainsKey(key))
            return false;

        var copy = new Waybill(waybill);

        waybills.Add(copy);
        descriptions.Add(copy.ToString());
        documents.Add(key, copy);
        textKeys.Add(key.ToString(), copy);

        return true;
    }

    public bool RemoveWaybill(Document key)
    {
        if (!documents.TryGetValue(key, out var waybill))
            return false;

        var index = waybills.IndexOf(waybill);

        waybills.RemoveAt(index);
        descriptions.RemoveAt(index);
        documents.Remove(key);
        textKeys.Remove(waybill.BaseDocument.ToString());

        return true;
    }

    public Waybill GetWaybill(int index)
    {
        return new Waybill(waybills[index]);
    }

    public (string Method, bool IsFound, long Ticks)[] MeasureSearch(
        Waybill target)
    {
        var key = target.BaseDocument;
        var keyText = key.ToString();
        var description = target.ToString();

        return new[]
        {
            Measure("List<Waybill>.Contains",
                () => waybills.Contains(target)),

            Measure("List<string>.Contains",
                () => descriptions.Contains(description)),

            Measure("Ключ Document",
                () => documents.ContainsKey(key)),

            Measure("Ключ string",
                () => textKeys.ContainsKey(keyText)),

            Measure("Значение Waybill",
                () => documents.ContainsValue(target))
        };
    }

    private static (string Method, bool IsFound, long Ticks) Measure(
        string method, Func<bool> search)
    {
        // Первый вызов не учитываем, чтобы компиляция метода не влияла на замер.
        search();

        var isFound = false;
        var timer = Stopwatch.StartNew();

        for (var i = 0; i < Repeats; i++)
            isFound = search();

        timer.Stop();

        return (method, isFound, timer.ElapsedTicks);
    }
}