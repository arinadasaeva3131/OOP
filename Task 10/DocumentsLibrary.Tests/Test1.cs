using System;
using DocumentsLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DocumentsLibrary.Tests
{
    [TestClass]
    public class DocumentsTests
    {
        [TestMethod]
        public void TestDocumentConstructorsAndEquals()
        {
            var first = new Document(new IdNumber(10), "Вектор", 2023);
            var copy = new Document(first);
            var defaultDoc = new Document();

            Assert.IsTrue(first.Equals(copy));
            Assert.AreEqual(first.GetHashCode(), copy.GetHashCode());
            Assert.IsFalse(first.Equals(defaultDoc));
            Assert.IsFalse(first.Equals(null));
        }

        [TestMethod]
        public void TestDerivedEqualsDoesNotMatchBase()
        {
            var receipt = new Receipt(new IdNumber(5), "Альфа", 2024, "Аренда", 1000);
            var check = new Check(new IdNumber(5), "Альфа", 2024, "Аренда", 1000, 2);

            Assert.IsFalse(receipt.Equals(check));
            Assert.IsFalse(check.Equals(receipt));
        }

        [TestMethod]
        public void TestWaybillTotalCostAndCopy()
        {
            var waybill = new Waybill(new IdNumber(7), "СтройСервис", 2024, "Кирпич", 10, 45.5);
            var copy = new Waybill(waybill);

            Assert.AreEqual(455.0, waybill.TotalCost);
            Assert.IsTrue(waybill.Equals(copy));
        }

        [TestMethod]
        public void TestInvalidYearThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Document(new IdNumber(1), "Альфа", 1800));
        }

        [TestMethod]
        public void TestEmptyOrganizationThrowsException()
        {
            Assert.Throws<ArgumentException>(() => new Document(new IdNumber(1), "   ", 2024));
        }

        [TestMethod]
        public void TestNegativeReceiptAmountThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Receipt(new IdNumber(1), "Альфа", 2024, "Услуга", -10));
        }

        [TestMethod]
        public void TestInvalidWaybillQuantityThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Waybill(new IdNumber(1), "Альфа", 2024, "Цемент", 0, 300));
        }

        [TestMethod]
        public void TestInvalidCashRegisterThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Check(new IdNumber(1), "Альфа", 2024, "Товар", 100, 0));
        }

        [TestMethod]
        public void TestCloneVsShallowCopy()
        {
            var original = new Check(new IdNumber(10), "Альфа", 2024, "Оплата", 500, 1);
            var shallowCopy = original.ShallowCopy();
            var deepClone = (Check)original.Clone();

            original.Id.Number = 77;

            Assert.AreEqual(77, shallowCopy.Id.Number);
            Assert.AreEqual(10, deepClone.Id.Number);
        }

        [TestMethod]
        public void TestSortByComparableAndComparer()
        {
            Document[] documents =
            {
                new Document(new IdNumber(20), "ТехноМир", 2025),
                new Receipt(new IdNumber(5), "Альфа", 2022, "Аренда", 500),
                new Waybill(new IdNumber(10), "Вектор", 2022, "Краска", 2, 100)
            };

            Array.Sort(documents);
            Assert.AreEqual(5, documents[0].Id.Number);
            Assert.AreEqual(10, documents[1].Id.Number);
            Assert.AreEqual(20, documents[2].Id.Number);

            var comparer = new SortByOrganization();
            Array.Sort(documents, comparer);
            Assert.AreEqual("Альфа", documents[0].Organization);
            Assert.AreEqual("Вектор", documents[1].Organization);
            Assert.AreEqual("ТехноМир", documents[2].Organization);

            var target = new Document(new IdNumber(1), "Вектор", 2024);
            var index = DocumentQueries.FindBinary(documents, target, comparer);
            Assert.AreEqual(1, index);

            var missingTarget = new Document(new IdNumber(1), "НетТакой", 2024);
            Assert.AreEqual(-1, DocumentQueries.FindBinary(documents, missingTarget, comparer));
        }

        [TestMethod]
        public void TestDocumentQueries()
        {
            Document[] documents =
            {
                new Waybill(new IdNumber(1), "Альфа", 2024, "Кирпич", 10, 50),
                new Waybill(new IdNumber(2), "Вектор", 2024, "кирпич", 4, 25),
                new Waybill(new IdNumber(3), "Вектор", 2024, "Цемент", 5, 100),
                new Check(new IdNumber(4), "Альфа", 2024, "Покупка", 1200, 1),
                new Check(new IdNumber(5), "Альфа", 2024, "Покупка", 300, 2),
                new Receipt(new IdNumber(6), "Альфа", 2024, "Аренда", 5000)
            };

            Assert.AreEqual(600.0, DocumentQueries.GetTotalWaybillCost(documents, "Кирпич"));
            Assert.AreEqual(1, DocumentQueries.CountChecksAboveAmount(documents, 500));
            Assert.AreEqual(1500.0, DocumentQueries.GetTotalChecksAmount(documents, "Альфа"));
        }

        [TestMethod]
        public void TestRandomInitAndEmployee()
        {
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

            var employee = (Employee)items[4];
            Assert.IsFalse(string.IsNullOrWhiteSpace(employee.Name));
            Assert.IsTrue(employee.Age >= 18 && employee.Age <= 100);
        }
    }
}