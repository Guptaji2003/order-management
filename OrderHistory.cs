using System;
using System.Collections.Generic;
using System.IO;

namespace OrderManagement
{
    public class OrderHistory
    {
        private const string HistoryFilePath = "order-history.txt";

        private readonly List<string> _entries = new();

        public void Save(OrderRequest request, OrderSummary summary)
        {
            _entries.Add(
                $"{summary.OrderId} - {request.CustomerName} - {summary.FinalAmount}");

            File.AppendAllText(
                HistoryFilePath,
                $"{summary.OrderId},{request.CustomerName},{request.Email},{summary.FinalAmount}{Environment.NewLine}");
        }

        public void Show()
        {
            Console.WriteLine("ORDER HISTORY");

            foreach (var entry in _entries)
            {
                Console.WriteLine(entry);
            }
        }
    }
}