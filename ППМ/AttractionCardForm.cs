using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;

namespace ППМ
{
    public partial class AttractionCardForm : Form
    {
        public class CartItem
        {
            public int TicketPositionId { get; set; }
            public string AttractionName { get; set; }
            public string TicketTypeName { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal LineTotal => Quantity * UnitPrice;
        }

        private readonly AttractionView _attraction;

        public CartItem SelectedItem { get; private set; }

        public AttractionCardForm(AttractionView attraction)
        {
            InitializeComponent();
            _attraction = attraction;
        }
    }
}
