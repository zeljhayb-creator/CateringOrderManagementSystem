
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CateringBusinessLogic;
using CateringDataLogic;

namespace CateringSystem.WinForms
{
    public partial class frmAdminDashboard : Form
    {
        private readonly CateringService cateringService;

        public frmAdminDashboard()
        {
            InitializeComponent();

            ICateringRepository repository = new CateringRepository();
            cateringService = new CateringService(repository);

            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            // Retrieve all orders from the JSON database
            List<CateringOrder> orders = cateringService.GetOrders();

            // Calculate order statistics
            int totalOrders = orders.Count;

            int pendingOrders = orders.Count(o =>
                o.OrderStatus == "Pending");

            int acceptedOrders = orders.Count(o =>
                o.OrderStatus == "Accepted");

            int declinedOrders = orders.Count(o =>
                o.OrderStatus == "Declined");

            // Display statistics
            lblTotalOrders.Text = totalOrders.ToString();

            lblPendingOrders.Text = pendingOrders.ToString();

            lblAcceptedOrders.Text = acceptedOrders.ToString();

            lblDeclinedOrders.Text = declinedOrders.ToString();
        }
    }
}
