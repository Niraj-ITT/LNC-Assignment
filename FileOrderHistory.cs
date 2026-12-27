using System;
using System.Collections.Generic;
using System.IO;

namespace OrderManagement
{
    public class FileOrderHistory : IOrderHistory
    {
        private readonly string _filePath;
        private readonly List<string> _entries = new();

        public FileOrderHistory(string filePath)
        {
            _filePath = filePath;
        }

        public void Save(Order order, OrderReceipt receipt)
        {
            _entries.Add($"{receipt.OrderId} - {order.CustomerName} - {receipt.FinalAmount}");

            string record = $"{receipt.OrderId},{order.CustomerName},{order.Email},{receipt.FinalAmount}";
            File.AppendAllText(_filePath, record + Environment.NewLine);
        }

        public IReadOnlyList<string> GetAll()
        {
            return _entries;
        }
    }
}
