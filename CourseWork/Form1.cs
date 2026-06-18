using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace CourseWork
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtName.Focus();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите имя студента.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            TestForm testForm = new TestForm(name);
            testForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            testForm.ShowDialog();
        }

        private void btnResults_Click(object sender, EventArgs e)
        {
            Form2 resultsForm = new Form2();
            resultsForm.ShowDialog();
        }
    }
}