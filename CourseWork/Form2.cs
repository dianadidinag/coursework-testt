using System;
using System.IO;
using System.Windows.Forms;

namespace CourseWork
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            LoadResults();
        }

        private void LoadResults()
        {
            listBox1.Items.Clear();

            if (!File.Exists("results.txt"))
            {
                listBox1.Items.Add(" Результатов пока нет.");
                return;
            }

            string[] lines = File.ReadAllLines("results.txt");
            if (lines.Length == 0)
            {
                listBox1.Items.Add(" Результатов пока нет.");
                return;
            }

            for (int i = lines.Length - 1; i >= 0; i--)
            {
                if (!string.IsNullOrWhiteSpace(lines[i]))
                    listBox1.Items.Add(lines[i].Trim());
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
