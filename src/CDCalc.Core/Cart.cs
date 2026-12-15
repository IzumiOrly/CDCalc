using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.VisualBasic;

namespace CDCalc.Core
{
    public record Cart
    {
        [JsonInclude]
        private IReadOnlyList<Item> Items { get; init; }
        
        [JsonInclude]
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
