using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace login
{
    public partial class Form2 : Form
    {
        string student_name;
        string ag_no;
        string degree;
        string gender;
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtstdname_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            student_name = txtstdname.Text;
            ag_no = txtagno.Text;
            degree = txtdegree.Text;
            gender ="";
            if (cmbgender.SelectedItem!=null) {
                gender= cmbgender.SelectedItem.ToString();
            }
            else
            {
                MessageBox.Show("select gender");
            }
            {
lblpanel.Text = "student_name : " + student_name + "\n" +
                    "ag : " + ag_no + "\n" +
                    "degree : " + degree + "\n" +
                    "gender : " + gender;

            }
        }

        private void cmbgender_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
