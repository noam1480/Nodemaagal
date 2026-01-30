using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp64
{
    public class Item
    {
        private int key;
        private int amount;

        public Item(int key, int amount)
        {
            this.key = key;
            this.amount = amount;
        }
        public int GetKey()
        {
            return key;
        }
        public int GetAmount() { return amount; }
        public void SetAmount(int amount) { this.amount = amount; }
        public override string ToString()
        {
            return key + " , " + amount;
        }

    }
}
