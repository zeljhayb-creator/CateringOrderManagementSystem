using CateringBusinessLogic;
using CateringDataLogic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CateringSystem.WinForms
{
    public partial class frmCustomerOrder : Form
    {
        private readonly ICateringRepository repository = new CateringRepository();
        private readonly CateringService cateringService;
        public frmCustomerOrder()
        {
            InitializeComponent();

            cateringService = new CateringService(repository);

            cboEventType.Items.AddRange(new string[]
            {
        "Birthday",
        "Wedding",
        "Corporate Event",
        "Other"
            });

            cboFoodOrder.Items.AddRange(new string[]
            {
        "Chicken",
        "Pork",
        "Beef",
        "Fish"
            });

            cboEventType.SelectedIndex = 0;
            cboFoodOrder.SelectedIndex = 0;
        }


        private void btnSubmitOrder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                string.IsNullOrWhiteSpace(txtContactNumber.Text) ||
                string.IsNullOrWhiteSpace(txtEmailAddress.Text) ||
                string.IsNullOrWhiteSpace(txtEventLocation.Text))
            {
                MessageBox.Show(
                    "Please complete your name, contact number, email address, and event location.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            CateringOrder order = new CateringOrder()
            {
                CustomerName = txtCustomerName.Text.Trim(),
                ContactNumber = txtContactNumber.Text.Trim(),
                EmailAddress = txtEmailAddress.Text.Trim(),

                EventType = cboEventType.Text,
                EventDate = dtpEventDate.Value.ToShortDateString(),
                EventLocation = txtEventLocation.Text.Trim(),
                AdditionalInstructions = txtAdditionalInstructions.Text.Trim(),

                NumberOfGuests = nudNumberOfGuests.Value.ToString(),
                FoodOrder = cboFoodOrder.Text,
                Quantity = nudQuantity.Value.ToString()
            };

            cateringService.SubmitOrder(order);

            using (frmOrderReceipt receipt = new frmOrderReceipt(order))
            {
                receipt.ShowDialog(this);
            }

            // Clear the form
            txtCustomerName.Clear();
            txtContactNumber.Clear();
            txtEmailAddress.Clear();
            txtEventLocation.Clear();
            txtAdditionalInstructions.Clear();

            cboEventType.SelectedIndex = 0;
            cboFoodOrder.SelectedIndex = 0;

            nudNumberOfGuests.Value = 1;
            nudQuantity.Value = 1;

            dtpEventDate.Value = DateTime.Today;
        }


        private void frmCustomerOrder_Load(object sender, EventArgs e)
        {

        }

        private void cboFoodOrder_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblFoodOrder_Click(object sender, EventArgs e)
        {

        }

        private void lblQuantity_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblCustomerName_Click(object sender, EventArgs e)
        {

        }

        private void lblNumberOfGuests_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
