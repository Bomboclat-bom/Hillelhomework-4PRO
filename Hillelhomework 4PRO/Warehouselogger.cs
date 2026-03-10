using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_4PRO
{
    public class WarehouseLogger
    {
        public void Subscribe(Warehouse warehouse)
        {
            warehouse.OnItemChanged += (index, item) =>
                Console.WriteLine($"Log: Item added to slot #{index}: {item}");
        }
    }
}
