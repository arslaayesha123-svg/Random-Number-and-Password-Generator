namespace login
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            lblstd_name = new Label();
            lblag_no = new Label();
            lbldegree = new Label();
            lblgender = new Label();
            txtstdname = new TextBox();
            txtagno = new TextBox();
            txtdegree = new TextBox();
            panelstudent = new Panel();
            lblpanel = new Label();
            lbldisplay = new Label();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem1 = new ToolStripMenuItem();
            previousToolStripMenuItem = new ToolStripMenuItem();
            btn_add = new Button();
            cmbgender = new ComboBox();
            pictureBox1 = new PictureBox();
            panelstudent.SuspendLayout();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblstd_name
            // 
            lblstd_name.AutoSize = true;
            lblstd_name.Location = new Point(64, 107);
            lblstd_name.Name = "lblstd_name";
            lblstd_name.Size = new Size(121, 25);
            lblstd_name.TabIndex = 0;
            lblstd_name.Text = "student name";
            // 
            // lblag_no
            // 
            lblag_no.AutoSize = true;
            lblag_no.Location = new Point(105, 158);
            lblag_no.Name = "lblag_no";
            lblag_no.Size = new Size(58, 25);
            lblag_no.TabIndex = 1;
            lblag_no.Text = "ag no";
            // 
            // lbldegree
            // 
            lbldegree.AutoSize = true;
            lbldegree.Location = new Point(105, 210);
            lbldegree.Name = "lbldegree";
            lbldegree.Size = new Size(67, 25);
            lbldegree.TabIndex = 2;
            lbldegree.Text = "degree";
            // 
            // lblgender
            // 
            lblgender.AutoSize = true;
            lblgender.Location = new Point(105, 255);
            lblgender.Name = "lblgender";
            lblgender.Size = new Size(68, 25);
            lblgender.TabIndex = 3;
            lblgender.Text = "gender";
            // 
            // txtstdname
            // 
            txtstdname.Location = new Point(207, 86);
            txtstdname.Multiline = true;
            txtstdname.Name = "txtstdname";
            txtstdname.Size = new Size(215, 46);
            txtstdname.TabIndex = 4;
            txtstdname.TextChanged += txtstdname_TextChanged;
            // 
            // txtagno
            // 
            txtagno.Location = new Point(207, 137);
            txtagno.Multiline = true;
            txtagno.Name = "txtagno";
            txtagno.Size = new Size(215, 46);
            txtagno.TabIndex = 5;
            // 
            // txtdegree
            // 
            txtdegree.Location = new Point(207, 189);
            txtdegree.Multiline = true;
            txtdegree.Name = "txtdegree";
            txtdegree.Size = new Size(215, 46);
            txtdegree.TabIndex = 7;
            txtdegree.TextChanged += textBox4_TextChanged;
            // 
            // panelstudent
            // 
            panelstudent.BackColor = SystemColors.Menu;
            panelstudent.BorderStyle = BorderStyle.Fixed3D;
            panelstudent.Controls.Add(lblpanel);
            panelstudent.Controls.Add(lbldisplay);
            panelstudent.Location = new Point(499, 86);
            panelstudent.Name = "panelstudent";
            panelstudent.Size = new Size(300, 215);
            panelstudent.TabIndex = 8;
            panelstudent.Paint += panel1_Paint;
            // 
            // lblpanel
            // 
            lblpanel.AutoSize = true;
            lblpanel.BackColor = SystemColors.ControlLightLight;
            lblpanel.Location = new Point(12, 21);
            lblpanel.Name = "lblpanel";
            lblpanel.Size = new Size(108, 25);
            lblpanel.TabIndex = 12;
            lblpanel.Text = "student info";
            // 
            // lbldisplay
            // 
            lbldisplay.AutoSize = true;
            lbldisplay.Location = new Point(12, 3);
            lbldisplay.Name = "lbldisplay";
            lbldisplay.Size = new Size(0, 25);
            lbldisplay.TabIndex = 11;
            // 
            // menuStrip1
            // 
            menuStrip1.BackgroundImage = (Image)resources.GetObject("menuStrip1.BackgroundImage");
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(835, 33);
            menuStrip1.TabIndex = 9;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(51, 29);
            fileToolStripMenuItem.Text = "file";
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.Size = new Size(146, 34);
            newToolStripMenuItem.Text = "new";
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem1, previousToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(58, 29);
            editToolStripMenuItem.Text = "edit";
            // 
            // newToolStripMenuItem1
            // 
            newToolStripMenuItem1.Name = "newToolStripMenuItem1";
            newToolStripMenuItem1.Size = new Size(182, 34);
            newToolStripMenuItem1.Text = "new";
            // 
            // previousToolStripMenuItem
            // 
            previousToolStripMenuItem.Name = "previousToolStripMenuItem";
            previousToolStripMenuItem.Size = new Size(182, 34);
            previousToolStripMenuItem.Text = "previous";
            // 
            // btn_add
            // 
            btn_add.Location = new Point(310, 327);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(112, 34);
            btn_add.TabIndex = 10;
            btn_add.Text = "add";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // cmbgender
            // 
            cmbgender.DisplayMember = "male";
            cmbgender.FormattingEnabled = true;
            cmbgender.Items.AddRange(new object[] { "Male", "Female" });
            cmbgender.Location = new Point(207, 252);
            cmbgender.Name = "cmbgender";
            cmbgender.Size = new Size(215, 33);
            cmbgender.TabIndex = 11;
            cmbgender.ValueMember = "female";
            cmbgender.SelectedIndexChanged += cmbgender_SelectedIndexChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.GradientInactiveCaption;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(-10, -147);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(845, 585);
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(835, 450);
            Controls.Add(cmbgender);
            Controls.Add(btn_add);
            Controls.Add(panelstudent);
            Controls.Add(txtdegree);
            Controls.Add(txtagno);
            Controls.Add(txtstdname);
            Controls.Add(lblgender);
            Controls.Add(lbldegree);
            Controls.Add(lblag_no);
            Controls.Add(lblstd_name);
            Controls.Add(menuStrip1);
            Controls.Add(pictureBox1);
            MainMenuStrip = menuStrip1;
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            panelstudent.ResumeLayout(false);
            panelstudent.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblstd_name;
        private Label lblag_no;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private Panel panel1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem previousToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private Label lbldegree;
        private Label lblgender;
        private TextBox txtstdname;
        private TextBox txtagno;
        private TextBox txtdegree;
        private Panel panelstudent;
        private Button btn_login;
        private Button btnadd;
        private Button btn_add;
        private Label lbldisplay;
        private ComboBox cmbgender;
        private Label lblpanel;
        private PictureBox pictureBox1;
        private ToolStripMenuItem newToolStripMenuItem1;
    }
}