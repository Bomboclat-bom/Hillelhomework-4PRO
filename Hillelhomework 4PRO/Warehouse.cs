using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_4PRO
{
    public class Warehouse
    {
        private string[] _items = new string[10];

        public event Action<int, string> OnItemChanged;

        public string this[int index]
        {
            get { return _items[index]; }
            set
            {
                _items[index] = value;
                OnItemChanged?.Invoke(index, value);
            }
        }

        public int Capacity => _items.Length;
    }
}
