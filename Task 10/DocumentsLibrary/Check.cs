using System;

namespace DocumentsLibrary
{
    public class Check : Receipt
    {
        private int cashRegisterNumber;

        public int CashRegisterNumber
        {
            get => cashRegisterNumber;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Номер кассы должен быть больше нуля.");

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
            CashRegisterNumber = InputHelper.ReadInt("Номер кассы: ", 1, 999);
        }

        public override void RandomInit()
        {
            base.RandomInit();
            CashRegisterNumber = Random.Next(1, 20);
        }

        public override object Clone()
        {
            return new Check(
                new IdNumber(Id.Number),
                Organization,
                Year,
                ServiceName,
                Amount,
                CashRegisterNumber);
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
                return base.GetHashCode() * 23 + CashRegisterNumber.GetHashCode();
            }
        }

        public override string ToString()
        {
            return $"Чек №{Id}, организация: {Organization}, год: {Year}, позиция: {ServiceName}, сумма: {Amount:F2} руб., касса №{CashRegisterNumber}";
        }
    }
}