using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ППМ
{
    public static class AppConstants
    {
        public const string AppTitle = "ИП Балахнов — аттракционы";

        public const string ConnectionString = @"Data Source=DESKTOP-AI0SAVL\SQLEXPRESS;Initial Catalog=BalakhnovAttractions;Integrated Security=True;TrustServerCertificate=True;";
        
        public const decimal DiscountPercent = 25m;
        public const int LowStockThreshold = 3;
        public const int ManyStockThreshold = 5;
    }
}
