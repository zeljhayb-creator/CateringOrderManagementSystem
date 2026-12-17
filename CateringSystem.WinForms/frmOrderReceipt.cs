
using System;
using System.Windows.Forms;
using CateringDataLogic;

namespace CateringSystem.WinForms
{
    public partial class frmOrderReceipt : Form
    {
        public frmOrderReceipt(CateringOrder order)
        {
            InitializeComponent();

            // Order ID
            lblOrderId.Text = "#" + order.OrderId.ToString("D4");

            // Customer details
            lblCustomerName.Text = "Customer: " + order.CustomerName;
            lblEventType.Text = "Event: " + order.EventType;
            lblEventDate.Text = "Event Date: " + order.EventDate;
            lblGuests.Text = "Number of Guests: " +
                order.NumberOfGuests;
            lblFoodOrder.Text = "Food: " + order.FoodOrder;
            lblQuantity.Text = "Quantity: " + order.Quantity;

            lblReceiptTitle.Text = "CATERING ORDER";
            lblReceiptSubtitle.Text = "ORDER CONFIRMATION RECEIPT";
            lblReceiptStatus.Text = "ORDER SUBMITTED";
            lblThankYou.Text =
                "Thank you for choosing our catering service!";

            btnClose.Click += btnClose_Click;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
