using System;
using System.Collections.Generic;
using System.Text;

namespace CDCalc.Core
{
    public record Item
    {
        int id { get; init; }
        string name { get; init; }
        float price { get; init; }

    }
}
