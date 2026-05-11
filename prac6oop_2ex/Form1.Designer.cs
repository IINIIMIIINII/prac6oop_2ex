namespace prac6oop_2ex
{
    partial class frmAuto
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAuto));
            label1 = new Label();
            button1 = new Button();
            txtSum = new TextBox();
            pictureBox1 = new PictureBox();
            cmbBenz = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            lblPrice = new Label();
            label8 = new Label();
            lblLitr = new Label();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(58, 176);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 0;
            label1.Text = "Сума";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 255, 192);
            button1.Location = new Point(58, 290);
            button1.Name = "button1";
            button1.Size = new Size(101, 23);
            button1.TabIndex = 1;
            button1.Text = "Розрахувати";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtSum
            // 
            txtSum.Location = new Point(113, 168);
            txtSum.Name = "txtSum";
            txtSum.Size = new Size(100, 23);
            txtSum.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(28, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(245, 150);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // cmbBenz
            // 
            cmbBenz.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBenz.FormattingEnabled = true;
            cmbBenz.Location = new Point(113, 208);
            cmbBenz.Name = "cmbBenz";
            cmbBenz.Size = new Size(100, 23);
            cmbBenz.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 211);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 6;
            label2.Text = "Паливо";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(219, 171);
            label3.Name = "label3";
            label3.Size = new Size(26, 15);
            label3.TabIndex = 7;
            label3.Text = "грн";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(165, 251);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 8;
            label4.Text = "грн/л";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(58, 251);
            label5.Name = "label5";
            label5.Size = new Size(32, 15);
            label5.TabIndex = 9;
            label5.Text = "Ціна";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(131, 251);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(28, 15);
            lblPrice.TabIndex = 10;
            lblPrice.Text = "0.00";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(58, 266);
            label8.Name = "label8";
            label8.Size = new Size(39, 15);
            label8.TabIndex = 12;
            label8.Text = "Літрів";
            // 
            // lblLitr
            // 
            lblLitr.AutoSize = true;
            lblLitr.Location = new Point(131, 266);
            lblLitr.Name = "lblLitr";
            lblLitr.Size = new Size(22, 15);
            lblLitr.TabIndex = 13;
            lblLitr.Text = "0.0";
            // 
            // button2
            // 
            button2.BackColor = Color.LightCoral;
            button2.Location = new Point(173, 290);
            button2.Name = "button2";
            button2.Size = new Size(72, 23);
            button2.TabIndex = 14;
            button2.Text = "Вийти";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // frmAuto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(301, 331);
            Controls.Add(button2);
            Controls.Add(lblLitr);
            Controls.Add(label8);
            Controls.Add(lblPrice);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbBenz);
            Controls.Add(pictureBox1);
            Controls.Add(txtSum);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "frmAuto";
            Text = "OKKO";
            Load += frmAuto_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private TextBox txtSum;
        private PictureBox pictureBox1;
        private ComboBox cmbBenz;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lblPrice;
        private Label label8;
        private Label lblLitr;
        private Button button2;
    }
}
