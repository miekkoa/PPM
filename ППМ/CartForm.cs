using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static ППМ.AttractionCardForm;

namespace ППМ
{
    public partial class CartForm : Form
    {
        private readonly List<CartItem> _items = new List<CartItem>();
        public bool Saved { get; set; }

        public CartForm()
        {
            InitializeComponent();
            dgvItems.AutoGenerateColumns = true;
        }

        public void AddItem(CartItem item)
        {
            var existing = _items.Find(i => i.TicketPositionId == item.TicketPositionId);

            if (existing != null)
                existing.Quantity += item.Quantity;
            else
                _items.Add(item);

            RefreshGrid();
        }

        private void RefreshGrid()
        {
            if (dgvItems == null)
                return;

            dgvItems.DataSource = null;
            dgvItems.DataSource = _items;

            if (dgvItems.Columns.Count == 0)
                return;

            if (_items.Count > 0)
            {
                dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dgvItems.Columns.Contains("TicketPositionId"))
                    dgvItems.Columns["TicketPositionId"].Visible = false;

                if (dgvItems.Columns.Contains("AttractionName"))
                    dgvItems.Columns["AttractionName"].HeaderText = "Аттракцион";

                if (dgvItems.Columns.Contains("TicketTypeName"))
                    dgvItems.Columns["TicketTypeName"].HeaderText = "Тип билета";

                if (dgvItems.Columns.Contains("Quantity"))
                    dgvItems.Columns["Quantity"].HeaderText = "Кол-во";

                if (dgvItems.Columns.Contains("UnitPrice"))
                {
                    dgvItems.Columns["UnitPrice"].HeaderText = "Цена";
                    dgvItems.Columns["UnitPrice"].DefaultCellStyle.Format = "F2";
                }

                if (dgvItems.Columns.Contains("LineTotal"))
                {
                    dgvItems.Columns["LineTotal"].HeaderText = "Сумма";
                    dgvItems.Columns["LineTotal"].DefaultCellStyle.Format = "F2";
                }
            }

            decimal total = 0;

            foreach (var i in _items)
                total += i.LineTotal;

            if (lblTotal != null)
                lblTotal.Text = "Итого: " + total.ToString("F2") + " руб.";
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null || dgvItems.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Выберите позицию для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvItems.CurrentRow.DataBoundItem is CartItem ci)
            {
                _items.Remove(ci);
                RefreshGrid();
            }
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (_items.Count == 0)
            {
                MessageBox.Show("Заказ пуст. Добавьте билеты.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var cf = new ClientForm())
            {
                if (cf.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DataAccess.SaveOrder(cf.LastName, cf.FirstName, cf.MiddleName, _items);
                        Saved = true;
                        MessageBox.Show("Заказ успешно оформлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _items.Clear();
                        Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Не удалось сохранить: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            _items.Clear();
            Close();
        }
    }
}
