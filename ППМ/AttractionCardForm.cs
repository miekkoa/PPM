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
            BindData();
        }

        private void BindData()
        {
            lblName.Text = _attraction.AttractionName;
            lblManufacturer.Text = "Производитель: " + _attraction.Manufacturer;
            lblCategory.Text = "Категория: " + _attraction.CategoryName + " / " + _attraction.SubcategoryName;
            lblPrice.Text = "Цена: " + _attraction.PriceWithDiscount.ToString("F2") + " руб.";
            lblDescription.Text = _attraction.Description;
            lblTechSpecs.Text = _attraction.TechSpecs;

            // Проверка картинки (заглушка)
            bool imageLoaded = false;
            if (!string.IsNullOrEmpty(_attraction.ImagePath))
            {
                string fullPath = System.IO.Path.Combine(AppContext.BaseDirectory, _attraction.ImagePath);
                if (System.IO.File.Exists(fullPath))
                {
                    pic.Image = Image.FromFile(fullPath);
                    imageLoaded = true;
                }
            }

            // Если картинки нет или файл не найден — рисуем заглушку
            if (!imageLoaded)
            {
                pic.Image = null;
                pic.BackColor = Color.LightGray;
                // Рисуем текст "Нет фото" на PictureBox
                pic.Paint += (s, e) =>
                {
                    TextRenderer.DrawText(e.Graphics, "Нет фото",
                        new Font("Calibri", 12, FontStyle.Bold),
                        pic.ClientRectangle, Color.DimGray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                };
            }

            var types = DataAccess.GetTicketTypes(_attraction.AttractionId);
            cmbTicketType.DataSource = types;
            cmbTicketType.DisplayMember = "TicketTypeName";
            cmbTicketType.ValueMember = "TicketPositionId";
        }

        

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!(cmbTicketType.SelectedItem is TicketTypeItem t))
            {
                MessageBox.Show("Выберите тип билета.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQty.Text, out int qty) || qty < 1 || qty > t.QuantityAvailable)
            {
                MessageBox.Show($"Количество должно быть от 1 до {t.QuantityAvailable}.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedItem = new CartItem
            {
                TicketPositionId = t.TicketPositionId,
                AttractionName = _attraction.AttractionName,
                TicketTypeName = t.TicketTypeName,
                Quantity = qty,
                UnitPrice = _attraction.PriceWithDiscount
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
