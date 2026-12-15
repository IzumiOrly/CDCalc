using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.VisualBasic;

namespace CDCalc.Core
{
    public readonly record struct Cart
    {
        [JsonInclude]
        private int Id { get; init; }

        [JsonInclude]
        private IReadOnlyList<Item> Items { get; init; }
        
        [JsonInclude]
        private float Total { get; init; }

        public Cart(int id, IReadOnlyList<Item> items)
        {
            Id = id;
            Items = items;
            Total = Items.Sum(item => item.GetPrice());
        }

        public int GetId()
        {
            return Id;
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
