#nullable disable
using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DocumentsLibrary.Tests;

[TestClass]
public class CollectionTests
{
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void TestAddFindRemove(bool isHashtable)
    {
        var documents = CreateDocuments(isHashtable);
        var document = new Document(new IdNumber(7), "Мир", 2026);

        Assert.IsTrue(
            DocumentQueries.AddDocument(documents, document));

        Assert.IsFalse(
            DocumentQueries.AddDocument(documents, new Document(document)));

        Assert.AreEqual(
            document, DocumentQueries.FindDocument(documents, 7));

        Assert.IsTrue(
            DocumentQueries.RemoveDocument(documents, 7));

        Assert.IsFalse(
            DocumentQueries.RemoveDocument(documents, 7));

        Assert.IsNull(
            DocumentQueries.FindDocument(documents, 7));

        Assert.AreEqual(6, documents.Count);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void TestQueries(bool isHashtable)
    {
        var documents = CreateDocuments(isHashtable);

        Assert.AreEqual(705.0,
            DocumentQueries.GetTotalWaybillCost(documents, "кабель"));

        Assert.AreEqual(0.0,
            DocumentQueries.GetTotalWaybillCost(documents, "Доска"));

        Assert.AreEqual(2,
            DocumentQueries.CountChecksAboveAmount(documents, 499.99));

        Assert.AreEqual(1,
            DocumentQueries.CountChecksAboveAmount(documents, 500));

        Assert.AreEqual(0,
            DocumentQueries.CountChecksAboveAmount(documents, 1200));

        Assert.AreEqual(1700.0,
            DocumentQueries.GetTotalChecksAmount(documents, "ВЕКТОР"));

        Assert.AreEqual(0.0,
            DocumentQueries.GetTotalChecksAmount(documents, "Альфа"));
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void TestSort(bool isHashtable)
    {
        var documents = CreateDocuments(isHashtable);

        var sortedDocuments =
            DocumentQueries.SortDocuments(documents);

        var numbers = new List<int>();

        foreach (var document in sortedDocuments)
            numbers.Add(document.Id.Number);

        CollectionAssert.AreEqual(
            new[] { 2, 5, 1, 4, 6, 3 }, numbers);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void TestClone(bool isHashtable)
    {
        var documents = CreateDocuments(isHashtable);
        var copies = DocumentQueries.CloneDocuments(documents);

        Assert.AreEqual(documents.GetType(), copies.GetType());
        Assert.AreEqual(documents.Count, copies.Count);

        foreach (Document original in documents.Values)
        {
            var copy = (Document)copies[original.Id.Number];

            Assert.AreEqual(original, copy);
            Assert.AreNotSame(original, copy);
            Assert.AreNotSame(original.Id, copy.Id);
        }

        ((Check)copies[3]).Amount = 100;

        Assert.AreEqual(500.0, ((Check)documents[3]).Amount);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void TestEmptyCollection(bool isHashtable)
    {
        var documents = CreateDocuments(isHashtable);

        documents.Clear();

        Assert.AreEqual(0,
            DocumentQueries.SortDocuments(documents).Count);

        Assert.AreEqual(0,
            DocumentQueries.CloneDocuments(documents).Count);

        Assert.AreEqual(0,
            DocumentQueries.CountChecksAboveAmount(documents, 0));

        Assert.AreEqual(0.0,
            DocumentQueries.GetTotalWaybillCost(documents, "Кабель"));

        Assert.AreEqual(0.0,
            DocumentQueries.GetTotalChecksAmount(documents, "Вектор"));

        Assert.IsNull(
            DocumentQueries.FindDocument(documents, 1));
    }

    [TestMethod]
    public void TestSearchPositions()
    {
        var collections = new TestCollections();

        Assert.AreEqual(1000, collections.Count);

        foreach (var index in new[] { 0, 500, 999 })
        {
            var target = collections.GetWaybill(index);

            Assert.AreNotSame(
                target, collections.GetWaybill(index));

            CheckSearch(collections, target, true);
        }

        var missing = new Waybill(
            new IdNumber(2001), "Вектор", 2025, "Кабель", 1001, 50);

        CheckSearch(collections, missing, false);
    }

    [TestMethod]
    public void TestChangeCollections()
    {
        var collections = new TestCollections(0);
        var waybill = new Waybill();

        Assert.IsTrue(collections.AddWaybill(waybill));

        Assert.IsFalse(
            collections.AddWaybill(new Waybill(waybill)));

        Assert.AreEqual(1, collections.Count);

        CheckSearch(collections, waybill, true);

        Assert.IsTrue(
            collections.RemoveWaybill(waybill.BaseDocument));

        Assert.IsFalse(
            collections.RemoveWaybill(waybill.BaseDocument));

        Assert.AreEqual(0, collections.Count);

        CheckSearch(collections, waybill, false);
    }

    [TestMethod]
    public void TestSameKeyDifferentValue()
    {
        var collections = new TestCollections(1);
        var target = collections.GetWaybill(0);

        target.Quantity++;

        var results = collections.MeasureSearch(target);

        Assert.IsFalse(results[0].IsFound);
        Assert.IsFalse(results[1].IsFound);
        Assert.IsTrue(results[2].IsFound);
        Assert.IsTrue(results[3].IsFound);
        Assert.IsFalse(results[4].IsFound);
    }

    [TestMethod]
    public void TestInvalidData()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new TestCollections(-1));

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new IdNumber(0));

        Assert.ThrowsExactly<ArgumentException>(
            () => new Document { Organization = " " });

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new Document { Year = 1899 });

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new Document { Year = 2101 });

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new Receipt { Amount = -1 });

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new Check { CashRegisterNumber = 0 });

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new Waybill { Quantity = 0 });

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new Waybill { UnitPrice = -1 });
    }

    private static IDictionary CreateDocuments(bool isHashtable)
    {
        IDictionary documents = isHashtable
            ? new Hashtable()
            : new Dictionary<int, Document>();

        DocumentQueries.FillDocuments(documents);

        return documents;
    }

    private static void CheckSearch(
        TestCollections collections, Waybill target, bool isExpected)
    {
        var results = collections.MeasureSearch(target);

        Assert.AreEqual(5, results.Length);

        foreach (var result in results)
        {
            Assert.AreEqual(
                isExpected, result.IsFound, result.Method);

            Assert.IsTrue(result.Ticks >= 0);
        }
    }
}