using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace apoy
{
    public partial class Student_Registration : Form
    {
        public static string profile = string.Empty;
        public Student_Registration()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1.Student student = new Form1.Student
            {
                Firstname = firstnameBox.Text,
                LastName = lastnameBox.Text,
                MiddleInitial = middleinitialBox.Text,
                BirthDate = birthdateBox.Value,
                Gender = genderBox.Text,
                Address = addressBox.Text,
                Course = courseBox.Text,
                Year = yearBox.Text,
                Image = profile,
            };

            Form1.students.Add(student);

            Form1.SaveToTextFile();

            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileChoose = new OpenFileDialog();
            fileChoose.Title = "Profile Picture";

            if (fileChoose.ShowDialog() == DialogResult.OK)
            {
                profile = fileChoose.FileName;
            }
        }
    }
}
