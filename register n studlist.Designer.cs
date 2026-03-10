namespace WinFormsApp16
{
    partial class register_n_studlist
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
            btnreg = new Button();
            btnstudlist = new Button();
            SuspendLayout();
            // 
            // btnreg
            // 
            btnreg.BackColor = SystemColors.ActiveBorder;
            btnreg.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnreg.Location = new Point(84, 161);
            btnreg.Name = "btnreg";
            btnreg.Size = new Size(294, 68);
            btnreg.TabIndex = 0;
            btnreg.Text = "REGISTER STUDENT";
            btnreg.UseVisualStyleBackColor = false;
            // 
            // btnstudlist
            // 
            btnstudlist.BackColor = SystemColors.ActiveBorder;
            btnstudlist.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnstudlist.Location = new Point(393, 161);
            btnstudlist.Name = "btnstudlist";
            btnstudlist.Size = new Size(306, 68);
            btnstudlist.TabIndex = 1;
            btnstudlist.Text = "STUDENT LIST";
            btnstudlist.UseVisualStyleBackColor = false;
            // 
            // register_n_studlist
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnstudlist);
            Controls.Add(btnreg);
            Name = "register_n_studlist";
            Text = "register_n_studlist";
            ResumeLayout(false);
        }

        #endregion

        private Button btnreg;
        private Button btnstudlist;
    }
}