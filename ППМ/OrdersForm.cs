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

            // ПРИНУДИТЕЛЬНО настраиваем таблицу ДО загрузки данных
            dgvOrders.AutoGenerateColumns = true;
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                var orders = DataAccess.GetOrders();

                dgvOrders.DataSource = null;
                dgvOrders.DataSource = orders;

                // Если данные есть, то столбцы точно существуют
                if (orders.Count > 0 && dgvOrders.Columns.Count > 0)
                {
                    if (dgvOrders.Columns.Contains("OrderId")) dgvOrders.Columns["OrderId"].HeaderText = "№";
                    if (dgvOrders.Columns.Contains("OrderDate"))
                    {
                        dgvOrders.Columns["OrderDate"].HeaderText = "Дата";
                        dgvOrders.Columns["OrderDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                    }
                    if (dgvOrders.Columns.Contains("ClientFullName")) dgvOrders.Columns["ClientFullName"].HeaderText = "Клиент";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке заказов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvOrders.Rows[e.RowIndex].DataBoundItem is OrderView ov)
            {
                using (var card = new OrderCardForm(ov, _user))
                    card.ShowDialog();
                LoadOrders();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null || dgvOrders.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите заказ в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!(dgvOrders.CurrentRow.DataBoundItem is OrderView ov)) return;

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
            using (var mainForm = new Form1(_user)) 
            {
                mainForm.ShowDialog();
            }
            this.Show();
            LoadOrders();
        }
    }
}
