using System.Collections.Generic;

namespace OrderManagement
{
    public interface IOrderHistory
    {
        void Save(Order order, OrderReceipt receipt);
        IReadOnlyList<string> GetAll();
    }
}
