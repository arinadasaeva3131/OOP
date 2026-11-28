using System;
using System.Collections;

namespace DocumentsLibrary
{
    public static class DocumentQueries
    {
        // Суммарная стоимость продукции заданного наименования по всем накладным (оператор as)
        public static double GetTotalWaybillCost(Document[] documents, string productName)
        {
            if (documents == null)
                throw new ArgumentNullException(nameof(documents));

            var totalCost = 0.0;
            foreach (var document in documents)
            {
                var waybill = document as Waybill;
                if (waybill != null
                    && string.Equals(waybill.ProductName, productName, StringComparison.OrdinalIgnoreCase))
                {
                    totalCost += waybill.TotalCost;
                }
            }

            return Math.Round(totalCost, 2);
        }

        // Количество чеков на сумму выше заданной (оператор is)
        public static int CountChecksAboveAmount(Document[] documents, double minAmount)
        {
            if (documents == null)
                throw new ArgumentNullException(nameof(documents));

            var count = 0;
            foreach (var document in documents)
            {
                if (document is Check check && check.Amount > minAmount)
                    count++;
            }

            return count;
        }

        // Общая сумма по всем чекам заданной организации (оператор typeof)
        public static double GetTotalChecksAmount(Document[] documents, string organization)
        {
            if (documents == null)
                throw new ArgumentNullException(nameof(documents));

            var totalAmount = 0.0;
            foreach (var document in documents)
            {
                if (document != null
                    && document.GetType() == typeof(Check)
                    && string.Equals(document.Organization, organization, StringComparison.OrdinalIgnoreCase))
                {
                    var check = (Check)document;
                    totalAmount += check.Amount;
                }
            }

            return Math.Round(totalAmount, 2);
        }

        // Бинарный поиск по предварительно отсортированному массиву
        public static int FindBinary(Document[] documents, Document target, IComparer comparer)
        {
            if (documents == null)
                throw new ArgumentNullException(nameof(documents));

            if (comparer == null)
                throw new ArgumentNullException(nameof(comparer));

            var left = 0;
            var right = documents.Length - 1;

            while (left <= right)
            {
                var middle = left + (right - left) / 2;
                var comparison = comparer.Compare(documents[middle], target);
                if (comparison == 0)
                    return middle;

                if (comparison < 0)
                    left = middle + 1;
                else
                    right = middle - 1;
            }

            return -1;
        }
    }
}