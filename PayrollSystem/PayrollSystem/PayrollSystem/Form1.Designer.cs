namespace PayrollSystem
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txbName = new System.Windows.Forms.TextBox();
            this.txbHoursWorked = new System.Windows.Forms.TextBox();
            this.txbDependants = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txbGrossPay = new System.Windows.Forms.TextBox();
            this.txbPAYEDeduction = new System.Windows.Forms.TextBox();
            this.txbUIFDeduction = new System.Windows.Forms.TextBox();
            this.txbMemebershipFee = new System.Windows.Forms.TextBox();
            this.txbTotalDeduction = new System.Windows.Forms.TextBox();
            this.txbNetPay = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(184, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(301, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mzansi Tech Contractors";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(111, 98);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(130, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Contractor Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(138, 145);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Hours Worked";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(74, 189);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(175, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "Number of Dependents";
            // 
            // txbName
            // 
            this.txbName.Location = new System.Drawing.Point(266, 95);
            this.txbName.Name = "txbName";
            this.txbName.Size = new System.Drawing.Size(176, 20);
            this.txbName.TabIndex = 4;
            // 
            // txbHoursWorked
            // 
            this.txbHoursWorked.Location = new System.Drawing.Point(266, 142);
            this.txbHoursWorked.Name = "txbHoursWorked";
            this.txbHoursWorked.Size = new System.Drawing.Size(176, 20);
            this.txbHoursWorked.TabIndex = 5;
            // 
            // txbDependants
            // 
            this.txbDependants.Location = new System.Drawing.Point(266, 186);
            this.txbDependants.Name = "txbDependants";
            this.txbDependants.Size = new System.Drawing.Size(176, 20);
            this.txbDependants.TabIndex = 6;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(147, 223);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(131, 35);
            this.btnCalculate.TabIndex = 7;
            this.btnCalculate.Text = "Calculate Net Pay";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(284, 223);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(74, 35);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(374, 223);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(68, 35);
            this.btnExit.TabIndex = 9;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(548, 98);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Gross Pay:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(516, 128);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "PAYE Deduction:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(527, 159);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(79, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "UIF Deduction:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(518, 189);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(88, 13);
            this.label8.TabIndex = 13;
            this.label8.Text = "Membership Fee:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(515, 223);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(91, 13);
            this.label9.TabIndex = 14;
            this.label9.Text = "Total Deductions:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(558, 255);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(48, 13);
            this.label10.TabIndex = 15;
            this.label10.Text = "Net Pay:";
            // 
            // txbGrossPay
            // 
            this.txbGrossPay.Location = new System.Drawing.Point(612, 95);
            this.txbGrossPay.Name = "txbGrossPay";
            this.txbGrossPay.Size = new System.Drawing.Size(100, 20);
            this.txbGrossPay.TabIndex = 16;
            // 
            // txbPAYEDeduction
            // 
            this.txbPAYEDeduction.Location = new System.Drawing.Point(612, 124);
            this.txbPAYEDeduction.Name = "txbPAYEDeduction";
            this.txbPAYEDeduction.Size = new System.Drawing.Size(100, 20);
            this.txbPAYEDeduction.TabIndex = 17;
            // 
            // txbUIFDeduction
            // 
            this.txbUIFDeduction.Location = new System.Drawing.Point(612, 156);
            this.txbUIFDeduction.Name = "txbUIFDeduction";
            this.txbUIFDeduction.Size = new System.Drawing.Size(100, 20);
            this.txbUIFDeduction.TabIndex = 18;
            // 
            // txbMemebershipFee
            // 
            this.txbMemebershipFee.Location = new System.Drawing.Point(612, 189);
            this.txbMemebershipFee.Name = "txbMemebershipFee";
            this.txbMemebershipFee.Size = new System.Drawing.Size(100, 20);
            this.txbMemebershipFee.TabIndex = 19;
            // 
            // txbTotalDeduction
            // 
            this.txbTotalDeduction.Location = new System.Drawing.Point(612, 220);
            this.txbTotalDeduction.Name = "txbTotalDeduction";
            this.txbTotalDeduction.Size = new System.Drawing.Size(100, 20);
            this.txbTotalDeduction.TabIndex = 20;
            // 
            // txbNetPay
            // 
            this.txbNetPay.Location = new System.Drawing.Point(612, 252);
            this.txbNetPay.Name = "txbNetPay";
            this.txbNetPay.Size = new System.Drawing.Size(100, 20);
            this.txbNetPay.TabIndex = 21;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MidnightBlue;
            this.ClientSize = new System.Drawing.Size(800, 331);
            this.Controls.Add(this.txbNetPay);
            this.Controls.Add(this.txbTotalDeduction);
            this.Controls.Add(this.txbMemebershipFee);
            this.Controls.Add(this.txbUIFDeduction);
            this.Controls.Add(this.txbPAYEDeduction);
            this.Controls.Add(this.txbGrossPay);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txbDependants);
            this.Controls.Add(this.txbHoursWorked);
            this.Controls.Add(this.txbName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txbName;
        private System.Windows.Forms.TextBox txbHoursWorked;
        private System.Windows.Forms.TextBox txbDependants;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txbGrossPay;
        private System.Windows.Forms.TextBox txbPAYEDeduction;
        private System.Windows.Forms.TextBox txbUIFDeduction;
        private System.Windows.Forms.TextBox txbMemebershipFee;
        private System.Windows.Forms.TextBox txbTotalDeduction;
        private System.Windows.Forms.TextBox txbNetPay;
    }
}

