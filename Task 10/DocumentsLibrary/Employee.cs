using System;

namespace DocumentsLibrary
{
    // Класс вне иерархии документов, но с поддержкой IInit
    public class Employee : IInit
    {
        private static readonly Random Random = new Random();

        private static readonly string[] Names =
        {
            "Иванов И.И.",
            "Петров П.П.",
            "Сидорова А.В.",
            "Козлов Д.С.",
            "Смирнова Е.А."
        };

        private string name;
        private int age;

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Имя сотрудника не может быть пустым.", nameof(value));

                name = value;
            }
        }

        public int Age
        {
            get => age;
            set
            {
                if (value < 18 || value > 100)
                    throw new ArgumentOutOfRangeException(nameof(value), "Возраст должен быть от 18 до 100.");

                age = value;
            }
        }

        public Employee()
        {
            Name = "Без имени";
            Age = 18;
        }

        public Employee(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public void Init()
        {
            Name = InputHelper.ReadNonEmptyString("ФИО сотрудника: ");
            Age = InputHelper.ReadInt("Возраст (18–100): ", 18, 100);
        }

        public void RandomInit()
        {
            Name = Names[Random.Next(Names.Length)];
            Age = Random.Next(20, 65);
        }

        public override string ToString()
        {
            return $"Сотрудник: {Name}, возраст: {Age}";
        }
    }
}