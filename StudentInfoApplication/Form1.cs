using System.Windows.Forms;
using System;

namespace StudentInfoApplication
{
    public partial class frmStudentInfo : Form
    {
        public frmStudentInfo()
        {

            InitializeComponent();
        }

        private void button1_clck(object sender, EventArgs e)
        {
            StudentInfo student = new StudentInfo(
            textBox1.Text,
            textBox3.Text,
            textBox2.Text
            );

            listBox1.Items.Add(student.StudentID);
            listBox2.Items.Add(student.FirstName);
            listBox3.Items.Add(student.LastName);
        }

        private void button6_clck(object sender, EventArgs e)
        {

            textBox1.Clear();
            textBox3.Clear();
            textBox2.Clear();
            textBox1.Focus();
        }
    }
}



