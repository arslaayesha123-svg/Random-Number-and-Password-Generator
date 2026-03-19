namespace login
{
    public partial class Form1 : Form
    {
        string username="ali";
        string password="123";
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblpassword_Click(object sender, EventArgs e)
        {

        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            username = txtUsername.Text;
            password = txtPassword.Text;
            if (txtUsername.Text == "ali" && txtPassword.Text == "123")
            {
                MessageBox.Show("log in successfully");

             

                Form2 f = new Form2();
                f.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("incorrect username or password");

            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            this.Close();   
        }
    }
}
