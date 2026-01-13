namespace WinForms.LAB1301
{
    partial class Form1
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
            txtName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtSalary = new TextBox();
            label3 = new Label();
            txtHour = new TextBox();
            label4 = new Label();
            txtRate = new TextBox();
            groupBox1 = new GroupBox();
            btnCalculate = new Button();
            lblResult = new Label();
            label5 = new Label();
            rdoPartTime = new RadioButton();
            rdoFullTime = new RadioButton();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(140, 53);
            txtName.Margin = new Padding(3, 4, 3, 4);
            txtName.Name = "txtName";
            txtName.Size = new Size(222, 29);
            txtName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(67, 56);
            label1.Name = "label1";
            label1.Size = new Size(67, 22);
            label1.TabIndex = 1;
            label1.Text = "ชื่อพนักงาน";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 93);
            label2.Name = "label2";
            label2.Size = new Size(97, 22);
            label2.TabIndex = 3;
            label2.Text = "เงินเดือนพนักงาน";
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(140, 90);
            txtSalary.Margin = new Padding(3, 4, 3, 4);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(222, 29);
            txtSalary.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(58, 130);
            label3.Name = "label3";
            label3.Size = new Size(76, 22);
            label3.TabIndex = 5;
            label3.Text = "ชั่วโมงทำงาน";
            // 
            // txtHour
            // 
            txtHour.Location = new Point(140, 127);
            txtHour.Margin = new Padding(3, 4, 3, 4);
            txtHour.Name = "txtHour";
            txtHour.Size = new Size(222, 29);
            txtHour.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(66, 167);
            label4.Name = "label4";
            label4.Size = new Size(68, 22);
            label4.TabIndex = 7;
            label4.Text = "ค่าตอบแทน";
            // 
            // txtRate
            // 
            txtRate.Location = new Point(140, 164);
            txtRate.Margin = new Padding(3, 4, 3, 4);
            txtRate.Name = "txtRate";
            txtRate.Size = new Size(222, 29);
            txtRate.TabIndex = 6;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 255, 192);
            groupBox1.Controls.Add(btnCalculate);
            groupBox1.Controls.Add(lblResult);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(rdoPartTime);
            groupBox1.Controls.Add(rdoFullTime);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtRate);
            groupBox1.Controls.Add(txtSalary);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtHour);
            groupBox1.Location = new Point(34, 34);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(748, 390);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.FromArgb(255, 192, 192);
            btnCalculate.Font = new Font("TH SarabunPSK", 21.7499962F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalculate.Location = new Point(430, 53);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(267, 66);
            btnCalculate.TabIndex = 12;
            btnCalculate.Text = "คำนวณค่าตอบแทน";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.FromArgb(192, 192, 255);
            lblResult.Font = new Font("TH SarabunPSK", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(430, 193);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(267, 80);
            lblResult.TabIndex = 11;
            lblResult.Text = "...";
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(430, 171);
            label5.Name = "label5";
            label5.Size = new Size(62, 22);
            label5.TabIndex = 10;
            label5.Text = "เงินที่ได้รับ";
            // 
            // rdoPartTime
            // 
            rdoPartTime.AutoSize = true;
            rdoPartTime.Location = new Point(140, 244);
            rdoPartTime.Name = "rdoPartTime";
            rdoPartTime.Size = new Size(66, 26);
            rdoPartTime.TabIndex = 9;
            rdoPartTime.Text = "ชั่วคราว";
            rdoPartTime.UseVisualStyleBackColor = true;
            // 
            // rdoFullTime
            // 
            rdoFullTime.AutoSize = true;
            rdoFullTime.Checked = true;
            rdoFullTime.Location = new Point(140, 212);
            rdoFullTime.Name = "rdoFullTime";
            rdoFullTime.Size = new Size(70, 26);
            rdoFullTime.TabIndex = 8;
            rdoFullTime.TabStop = true;
            rdoFullTime.Text = "เต็มเวลา";
            rdoFullTime.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(809, 436);
            Controls.Add(groupBox1);
            Font = new Font("TH SarabunPSK", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "ระบบคำนวณเงินเดือนพนักงาน";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtName;
        private Label label1;
        private Label label2;
        private TextBox txtSalary;
        private Label label3;
        private TextBox txtHour;
        private Label label4;
        private TextBox txtRate;
        private GroupBox groupBox1;
        private RadioButton rdoPartTime;
        private RadioButton rdoFullTime;
        private Button btnCalculate;
        private Label lblResult;
        private Label label5;
    }
}
