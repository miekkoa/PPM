using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ППМ
{
    public class OrderItemView
    {
        public int OrderItemId { get; set; }
        public string AttractionName { get; set; }
        public string Manufacturer { get; set; }
        public string TicketTypeName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;
    }
}
