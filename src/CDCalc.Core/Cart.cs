using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualBasic;

namespace CDCalc.Core
{
    public record Cart
    {
        private IReadOnlyList<Item> Items { get; init; }
        private float Total;

        public Cart(IReadOnlyList<Item>  items)
        {
            Items = items;
            Total = Items.Sum(Items => Items.GetPrice());
        }

        public IReadOnlyList<Item> GetItems()
        {
            return Items;
        }
        
        public float GetTotal()
        {
            return Total;
        }
        
    }
}
