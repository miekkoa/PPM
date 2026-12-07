using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ППМ
{
    public class AttractionView
    {
        public int AttractionId { get; set; }
        public string AttractionName { get; set; }
        public string Manufacturer { get; set; }
        public string CategoryName { get; set; }
        public string SubcategoryName { get; set; }
        public string Description { get; set; }
        public string TechSpecs { get; set; }
        public string ImagePath { get; set; }
        public decimal Price { get; set; }
        public decimal PriceWithDiscount { get; set; }
        public int TotalAvailable { get; set; }

        // Здесь вместо "много/мало" выводим реальное число
        public string StockDisplay => TotalAvailable.ToString();

        public bool IsLowStock => TotalAvailable <= 3;
    }
}
