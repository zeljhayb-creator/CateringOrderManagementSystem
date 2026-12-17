namespace CateringSystem.WinForms
{
    partial class frmOrderReceipt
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
            pnlReceipt = new Panel();
            lblQuantity = new Label();
            lblFoodOrder = new Label();
            lblGuests = new Label();
            lblEventDate = new Label();
            lblEventType = new Label();
            lblCustomerName = new Label();
            lblOrderDetailsTitle = new Label();
            lblOrderId = new Label();
            lblOrderIdTitle = new Label();
            lblReceiptStatus = new Label();
            lblReceiptSubtitle = new Label();
            lblReceiptTitle = new Label();
            lblThankYou = new Label();
            btnClose = new Button();
            pnlReceipt.SuspendLayout();
            SuspendLayout();
            // 
            // pnlReceipt
            // 
            pnlReceipt.BackColor = Color.White;
            pnlReceipt.BorderStyle = BorderStyle.FixedSingle;
            pnlReceipt.Controls.Add(lblQuantity);
            pnlReceipt.Controls.Add(lblFoodOrder);
            pnlReceipt.Controls.Add(lblGuests);
            pnlReceipt.Controls.Add(lblEventDate);
            pnlReceipt.Controls.Add(lblEventType);
            pnlReceipt.Controls.Add(lblCustomerName);
            pnlReceipt.Controls.Add(lblOrderDetailsTitle);
            pnlReceipt.Controls.Add(lblOrderId);
            pnlReceipt.Controls.Add(lblOrderIdTitle);
            pnlReceipt.Controls.Add(lblReceiptStatus);
            pnlReceipt.Controls.Add(lblReceiptSubtitle);
            pnlReceipt.Controls.Add(lblReceiptTitle);
            pnlReceipt.Location = new Point(85, 35);
            pnlReceipt.Name = "pnlReceipt";
            pnlReceipt.Size = new Size(460, 510);
            pnlReceipt.TabIndex = 0;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(25, 402);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(56, 15);
            lblQuantity.TabIndex = 11;
            lblQuantity.Text = "Quantity:";
            // 
            // lblFoodOrder
            // 
            lblFoodOrder.AutoSize = true;
            lblFoodOrder.Location = new Point(25, 367);
            lblFoodOrder.Name = "lblFoodOrder";
            lblFoodOrder.Size = new Size(37, 15);
            lblFoodOrder.TabIndex = 10;
            lblFoodOrder.Text = "Food:";
            // 
            // lblGuests
            // 
            lblGuests.AutoSize = true;
            lblGuests.Location = new Point(25, 332);
            lblGuests.Name = "lblGuests";
            lblGuests.Size = new Size(106, 15);
            lblGuests.TabIndex = 9;
            lblGuests.Text = "Number of Guests:";
            // 
            // lblEventDate
            // 
            lblEventDate.AutoSize = true;
            lblEventDate.Location = new Point(25, 297);
            lblEventDate.Name = "lblEventDate";
            lblEventDate.Size = new Size(66, 15);
            lblEventDate.TabIndex = 8;
            lblEventDate.Text = "Event Date:";
            // 
            // lblEventType
            // 
            lblEventType.AutoSize = true;
            lblEventType.Location = new Point(25, 262);
            lblEventType.Name = "lblEventType";
            lblEventType.Size = new Size(39, 15);
            lblEventType.TabIndex = 7;
            lblEventType.Text = "Event:";
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(25, 227);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(62, 15);
            lblCustomerName.TabIndex = 6;
            lblCustomerName.Text = "Customer:";
            // 
            // lblOrderDetailsTitle
            // 
            lblOrderDetailsTitle.AutoSize = true;
            lblOrderDetailsTitle.Location = new Point(25, 194);
            lblOrderDetailsTitle.Name = "lblOrderDetailsTitle";
            lblOrderDetailsTitle.Size = new Size(89, 15);
            lblOrderDetailsTitle.TabIndex = 5;
            lblOrderDetailsTitle.Text = "ORDER DETAILS";
            // 
            // lblOrderId
            // 
            lblOrderId.AutoSize = true;
            lblOrderId.Location = new Point(205, 147);
            lblOrderId.Name = "lblOrderId";
            lblOrderId.Size = new Size(38, 15);
            lblOrderId.TabIndex = 4;
            lblOrderId.Text = "#0001";
            // 
            // lblOrderIdTitle
            // 
            lblOrderIdTitle.AutoSize = true;
            lblOrderIdTitle.Location = new Point(177, 121);
            lblOrderIdTitle.Name = "lblOrderIdTitle";
            lblOrderIdTitle.Size = new Size(92, 15);
            lblOrderIdTitle.TabIndex = 3;
            lblOrderIdTitle.Text = "YOUR ORDER ID";
            // 
            // lblReceiptStatus
            // 
            lblReceiptStatus.AutoSize = true;
            lblReceiptStatus.Location = new Point(168, 96);
            lblReceiptStatus.Name = "lblReceiptStatus";
            lblReceiptStatus.Size = new Size(108, 15);
            lblReceiptStatus.TabIndex = 2;
            lblReceiptStatus.Text = "ORDER SUBMITTED";
            // 
            // lblReceiptSubtitle
            // 
            lblReceiptSubtitle.AutoSize = true;
            lblReceiptSubtitle.Location = new Point(132, 53);
            lblReceiptSubtitle.Name = "lblReceiptSubtitle";
            lblReceiptSubtitle.Size = new Size(180, 15);
            lblReceiptSubtitle.TabIndex = 1;
            lblReceiptSubtitle.Text = "ORDER CONFIRMATION RECEIPT";
            // 
            // lblReceiptTitle
            // 
            lblReceiptTitle.AutoSize = true;
            lblReceiptTitle.Location = new Point(168, 27);
            lblReceiptTitle.Name = "lblReceiptTitle";
            lblReceiptTitle.Size = new Size(101, 15);
            lblReceiptTitle.TabIndex = 0;
            lblReceiptTitle.Text = "CATERING ORDER";
            // 
            // lblThankYou
            // 
            lblThankYou.AutoSize = true;
            lblThankYou.Location = new Point(202, 555);
            lblThankYou.Name = "lblThankYou";
            lblThankYou.Size = new Size(241, 15);
            lblThankYou.TabIndex = 1;
            lblThankYou.Text = "Thank you for choosing our catering service!";
            // 
            // btnClose
            // 
            btnClose.Location = new Point(280, 576);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 23);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // frmOrderReceipt
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 244, 242);
            ClientSize = new Size(634, 611);
            Controls.Add(btnClose);
            Controls.Add(lblThankYou);
            Controls.Add(pnlReceipt);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "frmOrderReceipt";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Order Receipt";
            pnlReceipt.ResumeLayout(false);
            pnlReceipt.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlReceipt;
        private Label lblQuantity;
        private Label lblFoodOrder;
        private Label lblGuests;
        private Label lblEventDate;
        private Label lblEventType;
        private Label lblCustomerName;
        private Label lblOrderDetailsTitle;
        private Label lblOrderId;
        private Label lblOrderIdTitle;
        private Label lblReceiptStatus;
        private Label lblReceiptSubtitle;
        private Label lblReceiptTitle;
        private Label lblThankYou;
        private Button btnClose;
    }
}