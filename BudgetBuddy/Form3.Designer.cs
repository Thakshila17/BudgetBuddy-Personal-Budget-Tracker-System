namespace Budget_Tracker
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            pictureBox2 = new PictureBox();
            panel1 = new Panel();
            panel4 = new Panel();
            panel2 = new Panel();
            button8 = new Button();
            button6 = new Button();
            button7 = new Button();
            label2 = new Label();
            label11 = new Label();
            pictureBox4 = new PictureBox();
            label16 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(712, 372);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(341, 29);
            label1.TabIndex = 0;
            label1.Text = "MANAGE INCOME AND EXPENSE";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 64, 64);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Calibri", 12F, FontStyle.Bold);
            button1.ForeColor = Color.FromArgb(255, 224, 192);
            button1.Location = new Point(670, 453);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(408, 51);
            button1.TabIndex = 1;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(128, 64, 64);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Calibri", 12F, FontStyle.Bold);
            button2.ForeColor = Color.FromArgb(255, 224, 192);
            button2.Location = new Point(670, 532);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(408, 51);
            button2.TabIndex = 1;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(128, 64, 64);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Calibri", 12F, FontStyle.Bold);
            button3.ForeColor = Color.FromArgb(255, 224, 192);
            button3.Location = new Point(670, 611);
            button3.Margin = new Padding(4);
            button3.Name = "button3";
            button3.Size = new Size(408, 51);
            button3.TabIndex = 1;
            button3.Text = "Calculate Total";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(1323, 13);
            pictureBox2.Margin = new Padding(4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(30, 30);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 37;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(128, 64, 64);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(button8);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(0, -3);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(422, 772);
            panel1.TabIndex = 25;
            panel1.Paint += panel1_Paint_1;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(255, 224, 192);
            panel4.Location = new Point(11, 554);
            panel4.Margin = new Padding(4);
            panel4.Name = "panel4";
            panel4.Size = new Size(400, 1);
            panel4.TabIndex = 45;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 224, 192);
            panel2.Location = new Point(10, 89);
            panel2.Margin = new Padding(4);
            panel2.Name = "panel2";
            panel2.Size = new Size(400, 1);
            panel2.TabIndex = 44;
            // 
            // button8
            // 
            button8.BackColor = Color.Linen;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button8.ForeColor = Color.FromArgb(128, 64, 64);
            button8.Location = new Point(78, 299);
            button8.Margin = new Padding(4);
            button8.Name = "button8";
            button8.Size = new Size(256, 44);
            button8.TabIndex = 27;
            button8.Text = "Spending ";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.Linen;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button6.ForeColor = Color.FromArgb(128, 64, 64);
            button6.Location = new Point(78, 198);
            button6.Margin = new Padding(4);
            button6.Name = "button6";
            button6.Size = new Size(256, 46);
            button6.TabIndex = 26;
            button6.Text = "Savings";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(128, 64, 64);
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Calibri", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button7.ForeColor = Color.FromArgb(255, 224, 192);
            button7.Location = new Point(103, 679);
            button7.Margin = new Padding(4);
            button7.Name = "button7";
            button7.Size = new Size(208, 52);
            button7.TabIndex = 35;
            button7.Text = "LOGOUT";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(255, 224, 192);
            label2.Location = new Point(156, 35);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(118, 24);
            label2.TabIndex = 0;
            label2.Text = "DASHBOARD";
            label2.Click += label2_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Calibri", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(128, 64, 64);
            label11.Location = new Point(694, 159);
            label11.Name = "label11";
            label11.Size = new Size(285, 22);
            label11.TabIndex = 11;
            label11.Text = "YOUR PERSONAL FINANCE MANAGER";
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Transparent;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(1083, 48);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(146, 144);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 11;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Algerian", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(650, 101);
            label16.Margin = new Padding(4, 0, 4, 0);
            label16.Name = "label16";
            label16.Size = new Size(391, 58);
            label16.TabIndex = 1;
            label16.Text = "BudgetBuddy";
            label16.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(530, 58);
            label3.Name = "label3";
            label3.Size = new Size(144, 29);
            label3.TabIndex = 38;
            label3.Text = "Welcome to, ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Courgette", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(570, 225);
            label4.Name = "label4";
            label4.Size = new Size(561, 50);
            label4.TabIndex = 39;
            label4.Text = "Take control of your finances, track your spending, and \r\ngrow your savings - all in one place.";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            label4.Click += label4_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            ClientSize = new Size(1366, 768);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(pictureBox2);
            Controls.Add(label11);
            Controls.Add(pictureBox4);
            Controls.Add(panel1);
            Controls.Add(label16);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "Form3";
            SizeGripStyle = SizeGripStyle.Show;
            Text = "Form3";
            Load += Form3_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Panel panel1;
        private Button button7;
        private Button button6;
        private Button button8;
        private PictureBox pictureBox2;
        private Label label2;
        private Label label11;
        private PictureBox pictureBox4;
        private Label label16;
        private Panel panel2;
        private Panel panel4;
        private Label label3;
        private Label label4;
    }
}