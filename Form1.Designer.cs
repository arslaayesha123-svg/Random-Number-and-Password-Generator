namespace login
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
            components = new System.ComponentModel.Container();
            btn_login = new Button();
            btn_cancel = new Button();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            lblusername = new Label();
            lblpassword = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // btn_login
            // 
            btn_login.Location = new Point(362, 323);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(112, 34);
            btn_login.TabIndex = 0;
            btn_login.Text = "login";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // btn_cancel
            // 
            btn_cancel.Location = new Point(512, 323);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(112, 34);
            btn_cancel.TabIndex = 1;
            btn_cancel.Text = "cancel";
            btn_cancel.UseVisualStyleBackColor = true;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(362, 93);
            txtUsername.Multiline = true;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(273, 56);
            txtUsername.TabIndex = 2;
            txtUsername.TextChanged += textBox1_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(362, 187);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(273, 56);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblusername
            // 
            lblusername.AutoSize = true;
            lblusername.Font = new Font("Times New Roman", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblusername.Location = new Point(233, 110);
            lblusername.Name = "lblusername";
            lblusername.Size = new Size(110, 25);
            lblusername.TabIndex = 4;
            lblusername.Text = "username:";
            lblusername.Click += label1_Click;
            // 
            // lblpassword
            // 
            lblpassword.AutoSize = true;
            lblpassword.Font = new Font("Times New Roman", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblpassword.ImageAlign = ContentAlignment.MiddleLeft;
            lblpassword.Location = new Point(233, 204);
            lblpassword.MaximumSize = new Size(120, 120);
            lblpassword.Name = "lblpassword";
            lblpassword.Size = new Size(108, 25);
            lblpassword.TabIndex = 5;
            lblpassword.Text = "password:";
            lblpassword.Click += lblpassword_Click;
            // 
            // timer1
            // 
            timer1.Interval = 500;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblpassword);
            Controls.Add(lblusername);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(btn_cancel);
            Controls.Add(btn_login);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_login;
        private Button btn_cancel;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblusername;
        private Label lblpassword;
        private System.Windows.Forms.Timer timer1;
    }
}
