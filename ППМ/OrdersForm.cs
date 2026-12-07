using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ППМ
{
    public partial class OrdersForm : Form
    {
        private readonly User _user;

        public OrdersForm(User user)
        {
            InitializeComponent();
            _user = user;
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                dgvOrders.DataSource = null;
                dgvOrders.DataSource = DataAccess.GetOrders();
                if (dgvOrders.Columns.Count > 0)
                {
                    dgvOrders.Columns["OrderId"].HeaderText = "№";
                    dgvOrders.Columns["OrderDate"].HeaderText = "Дата";
                    dgvOrders.Columns["OrderDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                    dgvOrders.Columns["ClientFullName"].HeaderText = "Клиент";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvOrders.Rows[e.RowIndex].DataBoundItem is OrderView ov)
            {
                using (var card = new OrderCardForm(ov, _user)) card.ShowDialog();
                LoadOrders(); // обновить после закрытия
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!(dgvOrders.CurrentRow?.DataBoundItem is OrderView ov)) return;

            if (MessageBox.Show($"Удалить заказ №{ov.OrderId}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    DataAccess.DeleteOrder(ov.OrderId);
                    LoadOrders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            this.Hide();

            // Открываем главное окно каталога
            using (var mainForm = new Form1())
            {
                mainForm.ShowDialog();
            }

            // Когда каталог закрыт, снова показываем заказы и обновляем список
            this.Show();
            LoadOrders();
        }
    }
}
