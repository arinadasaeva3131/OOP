using System;

namespace DocumentsLibrary
{
    public class Document : IInit, IComparable, ICloneable
    {
        protected static readonly Random Random = new Random();

        private static readonly string[] Organizations =
        {
            "Ромашка",
            "Вектор",
            "СтройСервис",
            "ТехноМир",
            "Альфа"
        };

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
                    throw new ArgumentException("Название организации не может быть пустым.", nameof(value));

                organization = value;
            }
        }

        public int Year
        {
            get => year;
            set
            {
                if (value < 1900 || value > 2100)
                    throw new ArgumentOutOfRangeException(nameof(value), "Год должен быть в диапазоне 1900–2100.");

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

        public void ShowNonVirtual()
        {
            Console.WriteLine($"Документ №{Id}, организация: {Organization}, год: {Year}");
        }

        public virtual void Show()
        {
            Console.WriteLine(ToString());
        }

        public virtual void Init()
        {
            var number = InputHelper.ReadInt("Номер документа: ", 1, int.MaxValue);
            Id = new IdNumber(number);
            Organization = InputHelper.ReadNonEmptyString("Организация: ");
            Year = InputHelper.ReadInt("Год (1900–2100): ", 1900, 2100);
        }

        public virtual void RandomInit()
        {
            Id = new IdNumber(Random.Next(1, 10000));
            Organization = Organizations[Random.Next(Organizations.Length)];
            Year = Random.Next(2018, 2027);
        }

        public virtual object Clone()
        {
            return new Document(new IdNumber(Id.Number), Organization, Year);
        }

        public Document ShallowCopy()
        {
            return (Document)MemberwiseClone();
        }

        public int CompareTo(object obj)
        {
            if (obj == null)
                return 1;

            var other = obj as Document;
            if (other == null)
                throw new ArgumentException("Объект не является документом.", nameof(obj));

            var yearComparison = Year.CompareTo(other.Year);
            if (yearComparison != 0)
                return yearComparison;

            return Id.Number.CompareTo(other.Id.Number);
        }

        public override bool Equals(object obj)
        {
            // Проверка точного типа нужна, чтобы объекты базового и производного классов не считались равными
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
}