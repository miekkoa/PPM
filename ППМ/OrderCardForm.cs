using System;
using System.Windows.Forms;

namespace ППМ
{
    public partial class OrderCardForm : Form
    {
        private readonly OrderView _order;
        private readonly bool _isAdmin;

        public OrderCardForm(OrderView order, User user)
        {
            InitializeComponent();
            _order = order;
            _isAdmin = user != null && user.RoleName == "Администратор";

            lblOrderId.Text = $"Заказ №{order.OrderId} — {order.ClientFullName}";
            dtpDate.Value = order.OrderDate;

            dtpDate.Enabled = _isAdmin;
            btnSaveDate.Visible = _isAdmin;
            btnDeleteItem.Visible = _isAdmin;

            LoadItems();
        }

        private void LoadItems()
        {
            try
            {
                var items = DataAccess.GetOrderItems(_order.OrderId);
                dgvItems.DataSource = null;
                dgvItems.DataSource = items;

                if (dgvItems.Columns.Count > 0)
                {
                    dgvItems.Columns["OrderItemId"].Visible = false;
                    dgvItems.Columns["AttractionName"].HeaderText = "Аттракцион";
                    dgvItems.Columns["TicketTypeName"].HeaderText = "Тип билета";
                    dgvItems.Columns["Quantity"].HeaderText = "Кол-во";
                    dgvItems.Columns["UnitPrice"].HeaderText = "Цена";
                    dgvItems.Columns["LineTotal"].HeaderText = "Сумма";
                }

                decimal total = 0;

                foreach (var i in items) 
                    total += i.LineTotal;

                lblTotal.Text = "Итого: " + total.ToString("F2") + " руб.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void BtnSaveDate_Click(object sender, EventArgs e)
        {
            try
            {
                DataAccess.UpdateOrderDate(_order.OrderId, dtpDate.Value);
                MessageBox.Show("Дата обновлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null || dgvItems.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Выберите позицию для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!(dgvItems.CurrentRow.DataBoundItem is OrderItemView oi))
                return;

            if (MessageBox.Show("Удалить позицию? Остаток вернется на склад.", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    DataAccess.DeleteOrderItem(oi.OrderItemId);
                    LoadItems();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
