using System;
using System.Collections.Generic;

#nullable disable

namespace EF03
{
    public partial class OrderSubtotal
    {
        public int OrderId { get; set; }
        public decimal? Subtotal { get; set; }
    }
}
