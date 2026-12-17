
using System;
using System.Drawing;
using System.Windows.Forms;
using CateringBusinessLogic;
using CateringDataLogic;

namespace CateringSystem.WinForms
{
    public partial class frmTrackOrder : Form
    {
        private readonly CateringService cateringService;

        public frmTrackOrder()
        {
            InitializeComponent();

            ICateringRepository repository = new CateringRepository();
            cateringService = new CateringService(repository);

            btnSearch.Click += btnSearch_Click;
            btnBack.Click += btnBack_Click;

            pnlOrderDetails.Visible = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtOrderId.Text.Trim(), out int orderId))
            {
                MessageBox.Show(
                    "Please enter a valid Order ID.",
                    "Invalid Order ID",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            var order = cateringService.GetOrderById(orderId);

            if (order == null)
            {
                pnlOrderDetails.Visible = false;

                MessageBox.Show(
                    "Order not found. Please check your Order ID.",
                    "Order Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            pnlOrderDetails.Controls.Clear();

            Label lblOrderInfo = new Label();
            lblOrderInfo.AutoSize = true;
            lblOrderInfo.Location = new Point(10, 10);
            lblOrderInfo.Text =
                "Order ID: " + order.OrderId +
                "\nCustomer: " + order.CustomerName +
                "\nEvent: " + order.EventType +
                "\nStatus: " + order.OrderStatus;

            lblOrderInfo.Font = new Font(
                "Segoe UI", 10, FontStyle.Bold
            );

            pnlOrderDetails.Controls.Add(lblOrderInfo);

            Label lblStatusMessage = new Label();
            lblStatusMessage.AutoSize = true;
            lblStatusMessage.Location = new Point(10, 85);

            switch (order.OrderStatus)
            {
                case "Pending":
                    lblStatusMessage.Text =
                        "Your order is awaiting admin confirmation.";
                    lblStatusMessage.ForeColor = Color.DarkOrange;
                    break;

                case "Accepted":
                    lblStatusMessage.Text =
                        "Good news! Your order has been accepted.";
                    lblStatusMessage.ForeColor = Color.Green;
                    break;

                case "Declined":
                    lblStatusMessage.Text =
                        "Unfortunately, your order has been declined.";
                    lblStatusMessage.ForeColor = Color.Red;
                    break;

                default:
                    lblStatusMessage.Text =
                        "Order status: " + order.OrderStatus;
                    break;
            }

            pnlOrderDetails.Controls.Add(lblStatusMessage);

            pnlOrderDetails.Visible = true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
