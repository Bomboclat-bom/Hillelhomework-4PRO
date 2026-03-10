using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_4PRO
{
    public class ProductProcessor
    {
        private Predicate<string> _isValid = name => !string.IsNullOrWhiteSpace(name);
        private Func<string, string> _format = name => name.Trim().ToUpper();

        public void LoadProducts(Warehouse warehouse, List<string> products)
        {
            int cellIndex = 0;

            foreach (string product in products)
            {
                if (cellIndex >= warehouse.Capacity)
                    break;

                if (_isValid(product))
                {
                    warehouse[cellIndex] = _format(product);
                    cellIndex++;
                }
            }
        }
    }
}
