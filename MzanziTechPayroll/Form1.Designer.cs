namespace MzanziTechPayroll
{
    partial class frmPayroll
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            titleLabel = new Label();
            contractor = new Label();
            hours = new Label();
            Dependants = new Label();
            grosspay = new Label();
            PAYEdeduction = new Label();
            UIFdeduction = new Label();
            membership = new Label();
            totaldeductions = new Label();
            netpay = new Label();
            txtName = new TextBox();
            txtHours = new TextBox();
            txtDependants = new TextBox();
            txtGross = new TextBox();
            txtPAYE = new TextBox();
            txtUif = new TextBox();
            txtMembership = new TextBox();
            txtTotalDeduction = new TextBox();
            txtNet = new TextBox();
            btnCalculate = new Button();
            btnReset = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Showcard Gothic", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            titleLabel.Location = new Point(370, 44);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(533, 44);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Mzanzi Tech Contractors";
            // 
            // contractor
            // 
            contractor.AutoSize = true;
            contractor.Location = new Point(196, 197);
            contractor.Name = "contractor";
            contractor.Size = new Size(293, 35);
            contractor.TabIndex = 1;
            contractor.Text = "Contractor Name";
            // 
            // hours
            // 
            hours.AutoSize = true;
            hours.Location = new Point(235, 275);
            hours.Name = "hours";
            hours.Size = new Size(254, 35);
            hours.TabIndex = 2;
            hours.Text = "Hours Worked";
            // 
            // Dependants
            // 
            Dependants.AutoSize = true;
            Dependants.Location = new Point(112, 342);
            Dependants.Name = "Dependants";
            Dependants.Size = new Size(377, 35);
            Dependants.TabIndex = 3;
            Dependants.Text = "Number of Dependants";
            // 
            // grosspay
            // 
            grosspay.AutoSize = true;
            grosspay.Location = new Point(1140, 159);
            grosspay.Name = "grosspay";
            grosspay.Size = new Size(171, 35);
            grosspay.TabIndex = 4;
            grosspay.Text = "Gross Pay";
            // 
            // PAYEdeduction
            // 
            PAYEdeduction.AutoSize = true;
            PAYEdeduction.Location = new Point(1043, 223);
            PAYEdeduction.Name = "PAYEdeduction";
            PAYEdeduction.Size = new Size(268, 35);
            PAYEdeduction.TabIndex = 5;
            PAYEdeduction.Text = "PAYE Deduction";
            // 
            // UIFdeduction
            // 
            UIFdeduction.AutoSize = true;
            UIFdeduction.Location = new Point(1069, 292);
            UIFdeduction.Name = "UIFdeduction";
            UIFdeduction.Size = new Size(242, 35);
            UIFdeduction.TabIndex = 6;
            UIFdeduction.Text = "UIF Deduction";
            // 
            // membership
            // 
            membership.AutoSize = true;
            membership.Location = new Point(1047, 351);
            membership.Name = "membership";
            membership.Size = new Size(264, 35);
            membership.TabIndex = 7;
            membership.Text = "Membership Fee";
            // 
            // totaldeductions
            // 
            totaldeductions.AutoSize = true;
            totaldeductions.Location = new Point(1012, 415);
            totaldeductions.Name = "totaldeductions";
            totaldeductions.Size = new Size(299, 35);
            totaldeductions.TabIndex = 8;
            totaldeductions.Text = "Total Deductions";
            // 
            // netpay
            // 
            netpay.AutoSize = true;
            netpay.Location = new Point(1158, 472);
            netpay.Name = "netpay";
            netpay.Size = new Size(153, 35);
            netpay.TabIndex = 9;
            netpay.Text = "Net Pay: ";
            // 
            // txtName
            // 
            txtName.Location = new Point(538, 190);
            txtName.Name = "txtName";
            txtName.Size = new Size(287, 42);
            txtName.TabIndex = 10;
            // 
            // txtHours
            // 
            txtHours.Location = new Point(538, 268);
            txtHours.Name = "txtHours";
            txtHours.Size = new Size(287, 42);
            txtHours.TabIndex = 11;
            // 
            // txtDependants
            // 
            txtDependants.Location = new Point(538, 335);
            txtDependants.Name = "txtDependants";
            txtDependants.Size = new Size(287, 42);
            txtDependants.TabIndex = 12;
            // 
            // txtGross
            // 
            txtGross.Location = new Point(1361, 152);
            txtGross.Name = "txtGross";
            txtGross.ReadOnly = true;
            txtGross.Size = new Size(216, 42);
            txtGross.TabIndex = 13;
            // 
            // txtPAYE
            // 
            txtPAYE.Location = new Point(1361, 216);
            txtPAYE.Name = "txtPAYE";
            txtPAYE.ReadOnly = true;
            txtPAYE.Size = new Size(216, 42);
            txtPAYE.TabIndex = 14;
            // 
            // txtUif
            // 
            txtUif.Location = new Point(1361, 285);
            txtUif.Name = "txtUif";
            txtUif.ReadOnly = true;
            txtUif.Size = new Size(216, 42);
            txtUif.TabIndex = 15;
            // 
            // txtMembership
            // 
            txtMembership.Location = new Point(1361, 344);
            txtMembership.Name = "txtMembership";
            txtMembership.ReadOnly = true;
            txtMembership.Size = new Size(216, 42);
            txtMembership.TabIndex = 16;
            // 
            // txtTotalDeduction
            // 
            txtTotalDeduction.Location = new Point(1361, 408);
            txtTotalDeduction.Name = "txtTotalDeduction";
            txtTotalDeduction.ReadOnly = true;
            txtTotalDeduction.Size = new Size(216, 42);
            txtTotalDeduction.TabIndex = 17;
            // 
            // txtNet
            // 
            txtNet.Location = new Point(1361, 465);
            txtNet.Name = "txtNet";
            txtNet.ReadOnly = true;
            txtNet.Size = new Size(216, 42);
            txtNet.TabIndex = 18;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(183, 423);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(202, 44);
            btnCalculate.TabIndex = 19;
            btnCalculate.Text = "Calculate Net Pay";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(426, 423);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(162, 44);
            btnReset.TabIndex = 20;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(653, 423);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(172, 44);
            btnExit.TabIndex = 21;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // frmPayroll
            // 
            AutoScaleDimensions = new SizeF(20F, 35F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Plum;
            ClientSize = new Size(1618, 531);
            Controls.Add(btnExit);
            Controls.Add(btnReset);
            Controls.Add(btnCalculate);
            Controls.Add(txtNet);
            Controls.Add(txtTotalDeduction);
            Controls.Add(txtMembership);
            Controls.Add(txtUif);
            Controls.Add(txtPAYE);
            Controls.Add(txtGross);
            Controls.Add(txtDependants);
            Controls.Add(txtHours);
            Controls.Add(txtName);
            Controls.Add(netpay);
            Controls.Add(totaldeductions);
            Controls.Add(membership);
            Controls.Add(UIFdeduction);
            Controls.Add(PAYEdeduction);
            Controls.Add(grosspay);
            Controls.Add(Dependants);
            Controls.Add(hours);
            Controls.Add(contractor);
            Controls.Add(titleLabel);
            Font = new Font("Showcard Gothic", 14F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Margin = new Padding(6, 4, 6, 4);
            Name = "frmPayroll";
            Text = "Payroll";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Label contractor;
        private Label hours;
        private Label Dependants;
        private Label grosspay;
        private Label PAYEdeduction;
        private Label UIFdeduction;
        private Label membership;
        private Label totaldeductions;
        private Label netpay;
        private TextBox txtName;
        private TextBox txtHours;
        private TextBox txtDependants;
        private TextBox txtGross;
        private TextBox txtPAYE;
        private TextBox txtUif;
        private TextBox txtMembership;
        private TextBox txtTotalDeduction;
        private TextBox txtNet;
        private Button btnCalculate;
        private Button btnReset;
        private Button btnExit;
    }
}
