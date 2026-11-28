using System;

namespace DocumentsLibrary
{
    public class Waybill : Document
    {
        private static readonly string[] Products =
        {
            "Кирпич",
            "Цемент",
            "Доска",
            "Краска",
            "Кабель"
        };

        private string productName;
        private int quantity;
        private double unitPrice;

        public string ProductName
        {
            get => productName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Наименование товара не может быть пустым.", nameof(value));

                productName = value;
            }
        }

        public int Quantity
        {
            get => quantity;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Количество должно быть больше нуля.");

                quantity = value;
            }
        }

        public double UnitPrice
        {
            get => unitPrice;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Цена не может быть отрицательной.");

                unitPrice = Math.Round(value, 2);
            }
        }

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

        public new void ShowNonVirtual()
        {
            Console.WriteLine(ToString());
        }

        public override void Show()
        {
            Console.WriteLine(ToString());
        }

        public override void Init()
        {
            base.Init();
            ProductName = InputHelper.ReadNonEmptyString("Товар: ");
            Quantity = InputHelper.ReadInt("Количество: ", 1, 100000);
            UnitPrice = InputHelper.ReadDouble("Цена за единицу: ", 0);
        }

        public override void RandomInit()
        {
            base.RandomInit();
            ProductName = Products[Random.Next(Products.Length)];
            Quantity = Random.Next(1, 50);
            UnitPrice = Math.Round(Random.Next(50, 2000) + Random.NextDouble(), 2);
        }

        public override object Clone()
        {
            return new Waybill(
                new IdNumber(Id.Number),
                Organization,
                Year,
                ProductName,
                Quantity,
                UnitPrice);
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
            return $"Накладная №{Id}, организация: {Organization}, год: {Year}, товар: {ProductName}, кол-во: {Quantity}, цена: {UnitPrice:F2}, итого: {TotalCost:F2} руб.";
        }
    }
}