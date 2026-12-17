namespace CateringSystem.WinForms
{
    partial class frmAdminDashboard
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
            pnlHeader = new Panel();
            lblDashboardTitle = new Label();
            lblDashboardSubtitle = new Label();
            pnlTotalOrders = new Panel();
            lblTotalTitle = new Label();
            lblTotalOrders = new Label();
            pnlPendingOrders = new Panel();
            pnlAcceptedOrders = new Panel();
            pnlDeclinedOrders = new Panel();
            lblPendingTitle = new Label();
            lblPendingOrders = new Label();
            lblAcceptedTitle = new Label();
            lblAcceptedOrders = new Label();
            lblDeclinedTitle = new Label();
            lblDeclinedOrders = new Label();
            pnlHeader.SuspendLayout();
            pnlTotalOrders.SuspendLayout();
            pnlPendingOrders.SuspendLayout();
            pnlAcceptedOrders.SuspendLayout();
            pnlDeclinedOrders.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(112, 21, 42);
            pnlHeader.Controls.Add(lblDashboardSubtitle);
            pnlHeader.Controls.Add(lblDashboardTitle);
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1100, 120);
            pnlHeader.TabIndex = 0;
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.AutoSize = true;
            lblDashboardTitle.Font = new Font("Arial", 22F, FontStyle.Bold);
            lblDashboardTitle.ForeColor = Color.White;
            lblDashboardTitle.Location = new Point(129, 38);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(315, 35);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "ADMIN DASHBOARD";
            // 
            // lblDashboardSubtitle
            // 
            lblDashboardSubtitle.AutoSize = true;
            lblDashboardSubtitle.Font = new Font("Arial", 10F);
            lblDashboardSubtitle.ForeColor = Color.White;
            lblDashboardSubtitle.Location = new Point(161, 73);
            lblDashboardSubtitle.Name = "lblDashboardSubtitle";
            lblDashboardSubtitle.Size = new Size(238, 16);
            lblDashboardSubtitle.TabIndex = 1;
            lblDashboardSubtitle.Text = "Catering Order Management System";
            // 
            // pnlTotalOrders
            // 
            pnlTotalOrders.BackColor = Color.White;
            pnlTotalOrders.Controls.Add(lblTotalOrders);
            pnlTotalOrders.Controls.Add(lblTotalTitle);
            pnlTotalOrders.Location = new Point(42, 157);
            pnlTotalOrders.Name = "pnlTotalOrders";
            pnlTotalOrders.Size = new Size(240, 130);
            pnlTotalOrders.TabIndex = 1;
            // 
            // lblTotalTitle
            // 
            lblTotalTitle.AutoSize = true;
            lblTotalTitle.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblTotalTitle.ForeColor = Color.FromArgb(112, 21, 42);
            lblTotalTitle.Location = new Point(59, 28);
            lblTotalTitle.Name = "lblTotalTitle";
            lblTotalTitle.Size = new Size(126, 18);
            lblTotalTitle.TabIndex = 0;
            lblTotalTitle.Text = "TOTAL ORDERS";
            // 
            // lblTotalOrders
            // 
            lblTotalOrders.AutoSize = true;
            lblTotalOrders.Font = new Font("Arial", 28F, FontStyle.Bold);
            lblTotalOrders.Location = new Point(98, 56);
            lblTotalOrders.Name = "lblTotalOrders";
            lblTotalOrders.Size = new Size(41, 45);
            lblTotalOrders.TabIndex = 1;
            lblTotalOrders.Text = "0";
            // 
            // pnlPendingOrders
            // 
            pnlPendingOrders.BackColor = Color.White;
            pnlPendingOrders.Controls.Add(lblPendingOrders);
            pnlPendingOrders.Controls.Add(lblPendingTitle);
            pnlPendingOrders.Location = new Point(302, 157);
            pnlPendingOrders.Name = "pnlPendingOrders";
            pnlPendingOrders.Size = new Size(240, 130);
            pnlPendingOrders.TabIndex = 2;
            // 
            // pnlAcceptedOrders
            // 
            pnlAcceptedOrders.BackColor = Color.White;
            pnlAcceptedOrders.Controls.Add(lblAcceptedOrders);
            pnlAcceptedOrders.Controls.Add(lblAcceptedTitle);
            pnlAcceptedOrders.Location = new Point(42, 321);
            pnlAcceptedOrders.Name = "pnlAcceptedOrders";
            pnlAcceptedOrders.Size = new Size(240, 130);
            pnlAcceptedOrders.TabIndex = 3;
            // 
            // pnlDeclinedOrders
            // 
            pnlDeclinedOrders.BackColor = Color.White;
            pnlDeclinedOrders.Controls.Add(lblDeclinedOrders);
            pnlDeclinedOrders.Controls.Add(lblDeclinedTitle);
            pnlDeclinedOrders.Location = new Point(302, 321);
            pnlDeclinedOrders.Name = "pnlDeclinedOrders";
            pnlDeclinedOrders.Size = new Size(240, 130);
            pnlDeclinedOrders.TabIndex = 4;
            // 
            // lblPendingTitle
            // 
            lblPendingTitle.AutoSize = true;
            lblPendingTitle.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblPendingTitle.Location = new Point(50, 28);
            lblPendingTitle.Name = "lblPendingTitle";
            lblPendingTitle.Size = new Size(146, 18);
            lblPendingTitle.TabIndex = 0;
            lblPendingTitle.Text = "PENDING ORDERS";
            // 
            // lblPendingOrders
            // 
            lblPendingOrders.AutoSize = true;
            lblPendingOrders.Font = new Font("Arial", 28F, FontStyle.Bold);
            lblPendingOrders.ForeColor = Color.FromArgb(194, 142, 45);
            lblPendingOrders.Location = new Point(104, 56);
            lblPendingOrders.Name = "lblPendingOrders";
            lblPendingOrders.Size = new Size(41, 45);
            lblPendingOrders.TabIndex = 1;
            lblPendingOrders.Text = "0";
            // 
            // lblAcceptedTitle
            // 
            lblAcceptedTitle.AutoSize = true;
            lblAcceptedTitle.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblAcceptedTitle.Location = new Point(44, 28);
            lblAcceptedTitle.Name = "lblAcceptedTitle";
            lblAcceptedTitle.Size = new Size(159, 18);
            lblAcceptedTitle.TabIndex = 0;
            lblAcceptedTitle.Text = "ACCEPTED ORDERS";
            // 
            // lblAcceptedOrders
            // 
            lblAcceptedOrders.AutoSize = true;
            lblAcceptedOrders.Font = new Font("Arial", 28F, FontStyle.Bold);
            lblAcceptedOrders.ForeColor = Color.FromArgb(65, 130, 85);
            lblAcceptedOrders.Location = new Point(104, 56);
            lblAcceptedOrders.Name = "lblAcceptedOrders";
            lblAcceptedOrders.Size = new Size(41, 45);
            lblAcceptedOrders.TabIndex = 1;
            lblAcceptedOrders.Text = "0";
            // 
            // lblDeclinedTitle
            // 
            lblDeclinedTitle.AutoSize = true;
            lblDeclinedTitle.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblDeclinedTitle.ForeColor = Color.FromArgb(112, 21, 42);
            lblDeclinedTitle.Location = new Point(45, 28);
            lblDeclinedTitle.Name = "lblDeclinedTitle";
            lblDeclinedTitle.Size = new Size(154, 18);
            lblDeclinedTitle.TabIndex = 0;
            lblDeclinedTitle.Text = "DECLINED ORDERS";
            // 
            // lblDeclinedOrders
            // 
            lblDeclinedOrders.AutoSize = true;
            lblDeclinedOrders.Font = new Font("Arial", 28F, FontStyle.Bold);
            lblDeclinedOrders.ForeColor = Color.FromArgb(180, 65, 65);
            lblDeclinedOrders.Location = new Point(102, 56);
            lblDeclinedOrders.Name = "lblDeclinedOrders";
            lblDeclinedOrders.Size = new Size(41, 45);
            lblDeclinedOrders.TabIndex = 1;
            lblDeclinedOrders.Text = "0";
            // 
            // frmAdminDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 240);
            ClientSize = new Size(584, 541);
            Controls.Add(pnlDeclinedOrders);
            Controls.Add(pnlAcceptedOrders);
            Controls.Add(pnlPendingOrders);
            Controls.Add(pnlTotalOrders);
            Controls.Add(pnlHeader);
            ForeColor = Color.FromArgb(112, 21, 42);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmAdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Catering Admin Dashboard";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlTotalOrders.ResumeLayout(false);
            pnlTotalOrders.PerformLayout();
            pnlPendingOrders.ResumeLayout(false);
            pnlPendingOrders.PerformLayout();
            pnlAcceptedOrders.ResumeLayout(false);
            pnlAcceptedOrders.PerformLayout();
            pnlDeclinedOrders.ResumeLayout(false);
            pnlDeclinedOrders.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblDashboardSubtitle;
        private Label lblDashboardTitle;
        private Panel pnlTotalOrders;
        private Label lblTotalOrders;
        private Label lblTotalTitle;
        private Panel pnlPendingOrders;
        private Label lblPendingOrders;
        private Label lblPendingTitle;
        private Panel pnlAcceptedOrders;
        private Label lblAcceptedOrders;
        private Label lblAcceptedTitle;
        private Panel pnlDeclinedOrders;
        private Label lblDeclinedOrders;
        private Label lblDeclinedTitle;
    }
}