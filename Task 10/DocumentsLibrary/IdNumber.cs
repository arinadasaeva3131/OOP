using System;

namespace DocumentsLibrary
{
    // Отдельный ссылочный класс для демонстрации разницы между Clone и ShallowCopy
    public class IdNumber
    {
        private int number;

        public int Number
        {
            get => number;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Номер документа должен быть больше нуля.");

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
}