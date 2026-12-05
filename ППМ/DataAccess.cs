using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ППМ
{
    public static class DataAccess
    {
        public static User GetUserByLogin(string login)
        {
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(@"
                SELECT u.UserId, u.LastName, u.FirstName, u.MiddleName, u.Login, r.RoleName
                FROM Users u
                JOIN Roles r ON r.RoleId = u.RoleId
                WHERE u.Login = @login", conn))
            {
                cmd.Parameters.AddWithValue("@login", login);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return new User
                    {
                        UserId = reader.GetInt32(0),
                        LastName = reader.GetString(1),
                        FirstName = reader.GetString(2),
                        MiddleName = reader.IsDBNull(3) ? "" : reader.GetString(3),
                        Login = reader.GetString(4),
                        RoleName = reader.GetString(5)
                    };
                }
            }
        }

        public static DataTable GetCategories()
        {
            var dt = new DataTable();
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(
                "SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName", conn))
            {
                conn.Open();
                using (var adapter = new SqlDataAdapter(cmd)) adapter.Fill(dt);
            }
            return dt;
        }

        public static List<TicketTypeItem> GetTicketTypes(int attractionId)
        {
            var list = new List<TicketTypeItem>();
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(@"
                SELECT tp.TicketPositionId, tt.TicketTypeId, tt.TicketTypeName, tp.QuantityAvailable
                FROM TicketPositions tp
                JOIN TicketTypes tt ON tt.TicketTypeId = tp.TicketTypeId
                WHERE tp.AttractionId = @id AND tp.QuantityAvailable > 0", conn))
            {
                cmd.Parameters.AddWithValue("@id", attractionId);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new TicketTypeItem
                        {
                            TicketPositionId = reader.GetInt32(0),
                            TicketTypeId = reader.GetInt32(1),
                            TicketTypeName = reader.GetString(2),
                            QuantityAvailable = reader.GetInt32(3)
                        });
                    }
                }
            }
            return list;
        }

        public static List<AttractionView> GetCatalog(string search, int? categoryId, string sortOrder)
        {
            var result = new List<AttractionView>();
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand())
            {
                cmd.Connection = conn;

                string sql = @"
                    SELECT a.AttractionId, a.AttractionName, a.Manufacturer,
                           c.CategoryName, s.SubcategoryName,
                           a.Description, a.TechSpecs, a.ImagePath, a.Price,
                           ISNULL(SUM(tp.QuantityAvailable), 0) AS TotalAvailable
                    FROM Attractions a
                    JOIN Categories c ON c.CategoryId = a.CategoryId
                    JOIN Subcategories s ON s.SubcategoryId = a.SubcategoryId
                    LEFT JOIN TicketPositions tp ON tp.AttractionId = a.AttractionId
                    WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(search))
                {
                    sql += " AND (a.AttractionName LIKE @search OR a.Description LIKE @search)";
                    cmd.Parameters.AddWithValue("@search", "%" + search + "%");
                }
                if (categoryId.HasValue)
                {
                    sql += " AND a.CategoryId = @cat";
                    cmd.Parameters.AddWithValue("@cat", categoryId.Value);
                }

                sql += @"
                    GROUP BY a.AttractionId, a.AttractionName, a.Manufacturer,
                             c.CategoryName, s.SubcategoryName,
                             a.Description, a.TechSpecs, a.ImagePath, a.Price";

                if (sortOrder == "asc") sql += " ORDER BY a.Price ASC";
                else if (sortOrder == "desc") sql += " ORDER BY a.Price DESC";
                else sql += " ORDER BY a.AttractionName";

                cmd.CommandText = sql;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new AttractionView
                        {
                            AttractionId = reader.GetInt32(0),
                            AttractionName = reader.GetString(1),
                            Manufacturer = reader.GetString(2),
                            CategoryName = reader.GetString(3),
                            SubcategoryName = reader.GetString(4),
                            Description = reader.IsDBNull(5) ? "" : reader.GetString(5),
                            TechSpecs = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            ImagePath = reader.IsDBNull(7) ? null : reader.GetString(7),
                            Price = reader.GetDecimal(8),
                            TotalAvailable = reader.GetInt32(9)
                        };
                        bool eligible = IsDiscountEligible(item.AttractionId);
                        item.PriceWithDiscount = CalcDiscountPrice(item.Price, eligible);
                        result.Add(item);
                    }
                }
            }
            return result;
        }

        public static bool IsDiscountEligible(int attractionId)
        {
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(@"
                DECLARE @start date = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);
                DECLARE @prevStart date = DATEADD(MONTH, -1, @start);
                DECLARE @prevEnd   date = DATEADD(DAY, -1, @start);
                SELECT COUNT(*) FROM OrderItems oi
                JOIN Orders o ON o.OrderId = oi.OrderId
                JOIN TicketPositions tp ON tp.TicketPositionId = oi.TicketPositionId
                WHERE tp.AttractionId = @id
                  AND o.OrderDate BETWEEN @prevStart AND @prevEnd", conn))
            {
                cmd.Parameters.AddWithValue("@id", attractionId);
                conn.Open();
                return (int)cmd.ExecuteScalar() == 0;
            }
        }

        public static decimal CalcDiscountPrice(decimal price, bool eligible)
        {
            if (!eligible) return price;
            return Math.Round(price * (1 - AppConstants.DiscountPercent / 100m), 2);
        }
    }
}
