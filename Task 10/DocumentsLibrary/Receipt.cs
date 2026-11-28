using System;

namespace DocumentsLibrary
{
    public class Receipt : Document
    {
        private static readonly string[] Services =
        {
            "Аренда",
            "Доставка",
            "Ремонт",
            "Охрана",
            "Интернет"
        };

        private string serviceName;
        private double amount;

        public string ServiceName
        {
            get => serviceName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название услуги не может быть пустым.", nameof(value));

                serviceName = value;
            }
        }

        public double Amount
        {
            get => amount;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Сумма не может быть отрицательной.");

                amount = Math.Round(value, 2);
            }
        }

        public Receipt()
            : base()
        {
            ServiceName = "Услуга";
            Amount = 0;
        }

        public Receipt(IdNumber id, string organization, int year, string serviceName, double amount)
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
            ServiceName = InputHelper.ReadNonEmptyString("Услуга: ");
            Amount = InputHelper.ReadDouble("Сумма: ", 0);
        }

        public override void RandomInit()
        {
            base.RandomInit();
            ServiceName = Services[Random.Next(Services.Length)];
            Amount = Math.Round(Random.Next(100, 15000) + Random.NextDouble(), 2);
        }

        public override object Clone()
        {
            return new Receipt(new IdNumber(Id.Number), Organization, Year, ServiceName, Amount);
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
            return $"Квитанция №{Id}, организация: {Organization}, год: {Year}, услуга: {ServiceName}, сумма: {Amount:F2} руб.";
        }
    }
}