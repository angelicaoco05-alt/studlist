namespace WinFormsApp16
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
            lbluser = new Label();
            lblpass = new Label();
            txtuser = new TextBox();
            txtpass = new TextBox();
            btnlogin = new Button();
            SuspendLayout();
            // 
            // lbluser
            // 
            lbluser.AutoSize = true;
            lbluser.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbluser.Location = new Point(35, 55);
            lbluser.Name = "lbluser";
            lbluser.Size = new Size(91, 21);
            lbluser.TabIndex = 0;
            lbluser.Text = "Username:";
            // 
            // lblpass
            // 
            lblpass.AutoSize = true;
            lblpass.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblpass.Location = new Point(35, 98);
            lblpass.Name = "lblpass";
            lblpass.Size = new Size(86, 21);
            lblpass.TabIndex = 1;
            lblpass.Text = "Password:";
            // 
            // txtuser
            // 
            txtuser.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtuser.Location = new Point(132, 57);
            txtuser.Name = "txtuser";
            txtuser.Size = new Size(178, 29);
            txtuser.TabIndex = 2;
            // 
            // txtpass
            // 
            txtpass.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtpass.Location = new Point(132, 96);
            txtpass.Name = "txtpass";
            txtpass.Size = new Size(178, 29);
            txtpass.TabIndex = 3;
            // 
            // btnlogin
            // 
            btnlogin.BackColor = SystemColors.ActiveBorder;
            btnlogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnlogin.Location = new Point(132, 147);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(178, 33);
            btnlogin.TabIndex = 4;
            btnlogin.Text = "LOGIN";
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Click += btnlogin_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnlogin);
            Controls.Add(txtpass);
            Controls.Add(txtuser);
            Controls.Add(lblpass);
            Controls.Add(lbluser);
            Name = "Form1";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbluser;
        private Label lblpass;
        private TextBox txtuser;
        private TextBox txtpass;
        private Button btnlogin;
    }
}
