using System;
using System.Collections.Generic;
using System.Text;

namespace CDCalc.Core
{
    public record Cart
    {
        List<Item> items { get; init; }
    }
}
