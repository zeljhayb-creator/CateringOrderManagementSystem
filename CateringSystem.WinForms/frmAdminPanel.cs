
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using CateringBusinessLogic;
using CateringDataLogic;
using System.Linq;

namespace CateringSystem.WinForms
{
    public partial class frmAdminPanel : Form
    {
        private readonly CateringService cateringService;

        // Stores all customer orders
        private List<CateringOrder> allOrders = new List<CateringOrder>();

        public frmAdminPanel()
        {
            InitializeComponent();

            ICateringRepository repository = new CateringRepository();
            cateringService = new CateringService(repository);

            // DASHBOARD BUTTON
            btnDashboard.Click += btnDashboard_Click;

            // STATUS FILTER
            cboFilterStatus.Items.Clear();
            cboFilterStatus.Items.AddRange(new string[]
            {
                "All",
                "Pending",
                "Accepted",
                "Declined"
            });

            cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterStatus.SelectedIndex = 0;

            // EVENT TYPE FILTER
            cboFilterEventType.Items.Clear();
            cboFilterEventType.Items.AddRange(new string[]
            {
                "All",
                "Birthday",
                "Wedding",
                "Corporate Event",
                "Other"
            });

            cboFilterEventType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterEventType.SelectedIndex = 0;

            // FILTER EVENTS
            txtSearchCustomer.TextChanged += FilterOrders;
            cboFilterStatus.SelectedIndexChanged += FilterOrders;
            cboFilterEventType.SelectedIndexChanged += FilterOrders;

            btnResetFilter.Click += btnResetFilter_Click;
        }

        // OPEN DASHBOARD
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            frmAdminDashboard dashboard = new frmAdminDashboard();
            dashboard.ShowDialog();
        }

        // VIEW ALL ORDERS
        private void btnViewOrders_Click(object sender, EventArgs e)
        {
            allOrders = cateringService.GetOrders();

            dgvOrders.DataSource = null;
            dgvOrders.DataSource = allOrders;

            if (allOrders.Count == 0)
            {
                MessageBox.Show("No customer orders found.");
            }
        }

        // FILTER ORDERS
        private void FilterOrders(object sender, EventArgs e)
        {
            string search = txtSearchCustomer.Text.Trim();
            string status = cboFilterStatus.Text;
            string eventType = cboFilterEventType.Text;

            var filteredOrders = allOrders.Where(order =>
                (string.IsNullOrWhiteSpace(search) ||
                 (order.CustomerName ?? "").IndexOf(
                     search, StringComparison.OrdinalIgnoreCase) >= 0) &&

                (status == "All" || order.OrderStatus == status) &&

                (eventType == "All" || order.EventType == eventType)
            ).ToList();

            dgvOrders.DataSource = null;
            dgvOrders.DataSource = filteredOrders;
        }

        // RESET FILTER
        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            txtSearchCustomer.Clear();
            cboFilterStatus.SelectedIndex = 0;
            cboFilterEventType.SelectedIndex = 0;

            dgvOrders.DataSource = null;
            dgvOrders.DataSource = allOrders;
        }

        // ACCEPT ORDER
        private void btnAcceptOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            int orderId = Convert.ToInt32(
                dgvOrders.SelectedRows[0].Cells["OrderId"].Value
            );

            bool accepted = cateringService.AcceptOrder(orderId);

            if (accepted)
            {
                MessageBox.Show("Order accepted successfully!");

                btnViewOrders_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Unable to accept this order.");
            }
        }

        // DECLINE ORDER
        private void btnDeclineOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            int orderId = Convert.ToInt32(
                dgvOrders.SelectedRows[0].Cells["OrderId"].Value
            );

            bool declined = cateringService.DeclineOrder(orderId);

            if (declined)
            {
                MessageBox.Show("Order declined successfully!");

                btnViewOrders_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Unable to decline this order.");
            }
        }

        // EXIT
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
