using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static ППМ.AttractionCardForm;

namespace ППМ
{
    public partial class Form1 : Form
    {
        private User _currentUser;
        private readonly List<CartItem> _cartItems = new List<CartItem>();
        public Form1()
        {
            InitializeComponent();
            InitializeApp();
        }

        public Form1(User user)
        {
            InitializeComponent();
            _currentUser = user;
            InitializeApp();
        }

        private void InitializeApp()
        {
            Text = AppConstants.AppTitle;
            cmbSort.Items.AddRange(new object[] { "По наименованию", "По цене (возвр.)", "По цене (убыв.)" });
            cmbSort.SelectedIndex = 0;

            LoadLogo();
            LoadCategories();

            if (_currentUser != null)
                lblUser.Text = _currentUser.FullName + " (" + _currentUser.RoleName + ")";

            ApplyRole();
            LoadCatalog();
        }
        private void LoadLogo()
        {
            try
            {
                string path = Path.Combine(AppContext.BaseDirectory, "images", "logo.png");
                if (File.Exists(path))
                    picLogo.Image = Image.FromFile(path);
            }
            catch { }
        }

        private void LoadCategories()
        {
            try
            {
                var dt = DataAccess.GetCategories();

                cmbCategory.Items.Clear();
                cmbCategory.Items.Add("Все категории");

                foreach (System.Data.DataRow row in dt.Rows)
                    cmbCategory.Items.Add(new CategoryItem
                    {
                        Id = (int)row["CategoryId"],
                        Name = row["CategoryName"].ToString()
                    });
                cmbCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить категории: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCatalog()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                int? catId = null;

                if (cmbCategory.SelectedItem is CategoryItem ci) 
                    catId = ci.Id;

                string sort = cmbSort.SelectedIndex == 1 ? "asc" : cmbSort.SelectedIndex == 2 ? "desc" : "";

                var items = DataAccess.GetCatalog(search, catId, sort);

                dgvCatalog.DataSource = null;
                dgvCatalog.DataSource = items;

                if (dgvCatalog.Columns.Count > 0)
                {
                    dgvCatalog.Columns["AttractionId"].Visible = false;
                    dgvCatalog.Columns["ImagePath"].Visible = false;
                    dgvCatalog.Columns["Description"].Visible = false;
                    dgvCatalog.Columns["TechSpecs"].Visible = false;
                    dgvCatalog.Columns["Price"].Visible = false;
                    dgvCatalog.Columns["IsLowStock"].Visible = false;

                    dgvCatalog.Columns["CategoryName"].HeaderText = "Категория";
                    dgvCatalog.Columns["SubcategoryName"].HeaderText = "Подкатегория";
                    dgvCatalog.Columns["AttractionName"].HeaderText = "Наименование";
                    dgvCatalog.Columns["Manufacturer"].HeaderText = "Производитель";
                    dgvCatalog.Columns["PriceWithDiscount"].HeaderText = "Цена, руб.";
                    dgvCatalog.Columns["PriceWithDiscount"].DefaultCellStyle.Format = "F2";

                    dgvCatalog.Columns["TotalAvailable"].HeaderText = "Количество";

                    if (dgvCatalog.Columns.Contains("StockText"))
                        dgvCatalog.Columns["StockText"].Visible = false;

                    if (dgvCatalog.Columns.Contains("StockDisplay"))
                    {
                        dgvCatalog.Columns["StockDisplay"].HeaderText = "Количество";
                        dgvCatalog.Columns["StockDisplay"].Visible = false; 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить каталог: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e) => LoadCatalog();

        private void CmbCategory_SelectedIndexChanged(object sender, EventArgs e) => LoadCatalog();

        private void CmbSort_SelectedIndexChanged(object sender, EventArgs e) => LoadCatalog();

        private void DgvCatalog_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvCatalog.Rows.Count) 
                return;

            var row = dgvCatalog.Rows[e.RowIndex];

            if (row.DataBoundItem is AttractionView av && av.IsLowStock)
                row.DefaultCellStyle.BackColor = Color.FromArgb(0xFF, 0x80, 0x80);
            else
                row.DefaultCellStyle.BackColor = Color.White;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            using (var lf = new LoginForm())
            {
                if (lf.ShowDialog() == DialogResult.OK)
                {
                    _currentUser = lf.LoggedUser;
                    lblUser.Text = _currentUser.FullName + " (" + _currentUser.RoleName + ")";
                    ApplyRole();
                    LoadCatalog();
                }
            }
        }

        private void ApplyRole()
        {
            bool isLoggedIn = _currentUser != null;
            bool isStaff = isLoggedIn && (_currentUser.RoleName == "Менеджер" || _currentUser.RoleName == "Администратор");

            txtSearch.Enabled = isLoggedIn;
            cmbCategory.Enabled = isLoggedIn;
            cmbSort.Enabled = isLoggedIn;

            btnCart.Visible = isLoggedIn; 
            btnOrders.Visible = isStaff;
            btnLogin.Visible = !isLoggedIn;
            btnLogout.Visible = isLoggedIn;
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            _currentUser = null;
            lblUser.Text = "";
            ApplyRole();
            LoadCatalog();
        }

        private void DgvCatalog_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (_currentUser == null)
            {
                MessageBox.Show("Для оформления заказа необходимо войти в систему.", "Требуется вход", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvCatalog.Rows[e.RowIndex].DataBoundItem is AttractionView av)
            {
                using (var card = new AttractionCardForm(av))
                {
                    if (card.ShowDialog() == DialogResult.OK && card.SelectedItem != null)
                    {
                        var existing = _cartItems.Find(i => i.TicketPositionId == card.SelectedItem.TicketPositionId);

                        if (existing != null) 
                            existing.Quantity += card.SelectedItem.Quantity;
                        else 
                            _cartItems.Add(card.SelectedItem);

                        MessageBox.Show("Позиция добавлена в заказ.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void BtnCart_Click(object sender, EventArgs e)
        {
            if (_currentUser == null)
            {
                MessageBox.Show("Для оформления заказа необходимо войти в систему.", "Требуется вход", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Вы не выбрали ни одного билета. Дважды кликните по аттракциону в каталоге, чтобы добавить его в заказ.", "Корзина пуста", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var cart = new CartForm())
            {
                foreach (var item in _cartItems) 
                    cart.AddItem(item);

                cart.ShowDialog();

                if (cart.Saved)
                {
                    _cartItems.Clear();
                    LoadCatalog();
                }
            }
        }

        private void BtnOrders_Click(object sender, EventArgs e)
        {
            if (_currentUser == null) 
                return;
            using (var of = new OrdersForm(_currentUser)) of.ShowDialog();
            LoadCatalog(); 
        }
        public class CategoryItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public override string ToString() => Name;
        }
    }
}
