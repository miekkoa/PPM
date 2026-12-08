using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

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

            bool imageLoaded = false;
            if (!string.IsNullOrEmpty(_attraction.ImagePath))
            {
                string fullPath = Path.Combine(AppContext.BaseDirectory, _attraction.ImagePath);
                if (File.Exists(fullPath))
                {
                    pic.Image = Image.FromFile(fullPath);
                    imageLoaded = true;
                }
            }

            if (!imageLoaded)
            {
                pic.Image = null;
                pic.BackColor = Color.LightGray;
                pic.Paint += (s, e) => TextRenderer.DrawText(e.Graphics, "Нет фото", new Font("Calibri", 12, FontStyle.Bold), pic.ClientRectangle, Color.DimGray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            var types = DataAccess.GetTicketTypes(_attraction.AttractionId);
            cmbTicketType.DataSource = types;
            cmbTicketType.DisplayMember = "TicketTypeName";
            cmbTicketType.ValueMember = "TicketPositionId";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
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

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
