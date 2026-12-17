namespace CateringSystem.WinForms
{
    partial class frmAdminPanel
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            dgvOrders = new DataGridView();
            btnViewOrders = new Button();
            btnAcceptOrder = new Button();
            btnExit = new Button();
            btnDeclineOrder = new Button();
            lblSearch = new Label();
            txtSearchCustomer = new TextBox();
            lblStatus = new Label();
            cboFilterStatus = new ComboBox();
            lblEventType = new Label();
            cboFilterEventType = new ComboBox();
            btnResetFilter = new Button();
            btnDashboard = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(230, -19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(539, 79);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CATERING ADMIN PANEL";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvOrders
            // 
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(35, 99);
            dgvOrders.MultiSelect = false;
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(920, 359);
            dgvOrders.TabIndex = 1;
            // 
            // btnViewOrders
            // 
            btnViewOrders.Location = new Point(35, 474);
            btnViewOrders.Name = "btnViewOrders";
            btnViewOrders.Size = new Size(130, 40);
            btnViewOrders.TabIndex = 2;
            btnViewOrders.Text = "View Orders";
            btnViewOrders.UseVisualStyleBackColor = true;
            btnViewOrders.Click += btnViewOrders_Click;
            // 
            // btnAcceptOrder
            // 
            btnAcceptOrder.Location = new Point(335, 474);
            btnAcceptOrder.Name = "btnAcceptOrder";
            btnAcceptOrder.Size = new Size(130, 40);
            btnAcceptOrder.TabIndex = 3;
            btnAcceptOrder.Text = "Accept Order";
            btnAcceptOrder.UseVisualStyleBackColor = true;
            btnAcceptOrder.Click += btnAcceptOrder_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(855, 474);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 40);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnDeclineOrder
            // 
            btnDeclineOrder.Location = new Point(482, 474);
            btnDeclineOrder.Name = "btnDeclineOrder";
            btnDeclineOrder.Size = new Size(130, 40);
            btnDeclineOrder.TabIndex = 5;
            btnDeclineOrder.Text = "Decline Order";
            btnDeclineOrder.UseVisualStyleBackColor = true;
            btnDeclineOrder.Click += btnDeclineOrder_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(35, 66);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(100, 15);
            lblSearch.TabIndex = 6;
            lblSearch.Text = "Search Customer:";
            // 
            // txtSearchCustomer
            // 
            txtSearchCustomer.Location = new Point(141, 63);
            txtSearchCustomer.Name = "txtSearchCustomer";
            txtSearchCustomer.Size = new Size(200, 23);
            txtSearchCustomer.TabIndex = 7;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(357, 66);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(75, 15);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Order Status:";
            // 
            // cboFilterStatus
            // 
            cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterStatus.FormattingEnabled = true;
            cboFilterStatus.Location = new Point(438, 63);
            cboFilterStatus.Name = "cboFilterStatus";
            cboFilterStatus.Size = new Size(121, 23);
            cboFilterStatus.TabIndex = 9;
            // 
            // lblEventType
            // 
            lblEventType.AutoSize = true;
            lblEventType.Location = new Point(576, 66);
            lblEventType.Name = "lblEventType";
            lblEventType.Size = new Size(66, 15);
            lblEventType.TabIndex = 10;
            lblEventType.Text = "Event Type:";
            // 
            // cboFilterEventType
            // 
            cboFilterEventType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterEventType.FormattingEnabled = true;
            cboFilterEventType.Location = new Point(648, 63);
            cboFilterEventType.Name = "cboFilterEventType";
            cboFilterEventType.Size = new Size(121, 23);
            cboFilterEventType.TabIndex = 11;
            // 
            // btnResetFilter
            // 
            btnResetFilter.Location = new Point(798, 63);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(75, 23);
            btnResetFilter.TabIndex = 12;
            btnResetFilter.Text = "Reset Filter";
            btnResetFilter.UseVisualStyleBackColor = true;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = SystemColors.Control;
            btnDashboard.Font = new Font("Segoe UI", 9F);
            btnDashboard.ForeColor = SystemColors.ControlText;
            btnDashboard.Location = new Point(185, 474);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(130, 40);
            btnDashboard.TabIndex = 13;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // frmAdminPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 561);
            Controls.Add(btnDashboard);
            Controls.Add(btnResetFilter);
            Controls.Add(cboFilterEventType);
            Controls.Add(lblEventType);
            Controls.Add(cboFilterStatus);
            Controls.Add(lblStatus);
            Controls.Add(txtSearchCustomer);
            Controls.Add(lblSearch);
            Controls.Add(btnDeclineOrder);
            Controls.Add(btnExit);
            Controls.Add(btnAcceptOrder);
            Controls.Add(btnViewOrders);
            Controls.Add(dgvOrders);
            Controls.Add(lblTitle);
            Name = "frmAdminPanel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Catering Admin Panel";
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private DataGridView dgvOrders;
        private Button btnViewOrders;
        private Button btnAcceptOrder;
        private Button btnExit;
        private Button btnDeclineOrder;
        private Label lblSearch;
        private TextBox txtSearchCustomer;
        private Label lblStatus;
        private ComboBox cboFilterStatus;
        private Label lblEventType;
        private ComboBox cboFilterEventType;
        private Button btnResetFilter;
        private Button btnDashboard;
    }
}