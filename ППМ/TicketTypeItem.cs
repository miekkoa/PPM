using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ППМ
{
    public class TicketTypeItem
    {
        public int TicketPositionId { get; set; }
        public int TicketTypeId { get; set; }
        public string TicketTypeName { get; set; }
        public int QuantityAvailable { get; set; }
    }
}
