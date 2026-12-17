namespace CateringSystem.WinForms
{
    partial class frmTrackOrder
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
            lblInstruction = new Label();
            txtOrderId = new TextBox();
            btnSearch = new Button();
            pnlOrderDetails = new Panel();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(312, 63);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(94, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Track Your Order";
            // 
            // lblInstruction
            // 
            lblInstruction.AutoSize = true;
            lblInstruction.Location = new Point(290, 88);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(143, 15);
            lblInstruction.TabIndex = 1;
            lblInstruction.Text = "Enter your Order ID below";
            // 
            // txtOrderId
            // 
            txtOrderId.Location = new Point(306, 120);
            txtOrderId.Name = "txtOrderId";
            txtOrderId.Size = new Size(100, 23);
            txtOrderId.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(312, 163);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Track Order";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // pnlOrderDetails
            // 
            pnlOrderDetails.Location = new Point(157, 232);
            pnlOrderDetails.Name = "pnlOrderDetails";
            pnlOrderDetails.Size = new Size(400, 200);
            pnlOrderDetails.TabIndex = 4;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(312, 203);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // frmTrackOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 240);
            ClientSize = new Size(734, 511);
            Controls.Add(btnBack);
            Controls.Add(pnlOrderDetails);
            Controls.Add(btnSearch);
            Controls.Add(txtOrderId);
            Controls.Add(lblInstruction);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "frmTrackOrder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Track Your Order";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblInstruction;
        private TextBox txtOrderId;
        private Button btnSearch;
        private Panel pnlOrderDetails;
        private Button btnBack;
    }
}