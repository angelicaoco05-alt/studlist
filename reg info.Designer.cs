namespace WinFormsApp16
{
    partial class reg_info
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
            lblinfo = new Label();
            lblname = new Label();
            lbllast = new Label();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            textBox3 = new TextBox();
            label3 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // lblinfo
            // 
            lblinfo.AutoSize = true;
            lblinfo.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblinfo.Location = new Point(12, 9);
            lblinfo.Name = "lblinfo";
            lblinfo.Size = new Size(499, 40);
            lblinfo.TabIndex = 0;
            lblinfo.Text = "REGISTER STUDENT INFORMATION";
            // 
            // lblname
            // 
            lblname.AutoSize = true;
            lblname.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblname.Location = new Point(24, 71);
            lblname.Name = "lblname";
            lblname.Size = new Size(96, 21);
            lblname.TabIndex = 1;
            lblname.Text = "First Name:";
            // 
            // lbllast
            // 
            lbllast.AutoSize = true;
            lbllast.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbllast.Location = new Point(26, 115);
            lbllast.Name = "lbllast";
            lbllast.Size = new Size(94, 21);
            lbllast.TabIndex = 2;
            lbllast.Text = "Last Name:";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(129, 157);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(206, 29);
            comboBox1.TabIndex = 3;
            // 
            // comboBox2
            // 
            comboBox2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(129, 205);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(206, 29);
            comboBox2.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(129, 69);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(206, 29);
            textBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(129, 113);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(206, 29);
            textBox2.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(26, 208);
            label1.Name = "label1";
            label1.Size = new Size(71, 21);
            label1.TabIndex = 7;
            label1.Text = "Section:";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(26, 160);
            label2.Name = "label2";
            label2.Size = new Size(66, 21);
            label2.TabIndex = 8;
            label2.Text = "Course:";
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox3.Location = new Point(129, 258);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(206, 29);
            textBox3.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(26, 261);
            label3.Name = "label3";
            label3.Size = new Size(44, 21);
            label3.TabIndex = 10;
            label3.Text = "Age:";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveBorder;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(129, 305);
            button1.Name = "button1";
            button1.Size = new Size(206, 46);
            button1.TabIndex = 11;
            button1.Text = "SAVE RECORD";
            button1.UseVisualStyleBackColor = false;
            // 
            // reg_info
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(textBox3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(lbllast);
            Controls.Add(lblname);
            Controls.Add(lblinfo);
            Name = "reg_info";
            Text = "reg_info";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblinfo;
        private Label lblname;
        private Label lbllast;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label1;
        private Label label2;
        private TextBox textBox3;
        private Label label3;
        private Button button1;
    }
}