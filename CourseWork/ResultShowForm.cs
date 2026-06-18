using System;
using System.Drawing;
using System.Windows.Forms;

namespace CourseWork
{
    public partial class ResultShowForm : Form
    {
        public ResultShowForm(string studentName, int correct, int total, double percent, string grade)
        {
            InitializeComponent();

            lblName.Text = "Студент: " + studentName;
            lblCorrect.Text = "Правильно: " + correct + " из " + total;
            lblPercent.Text = "Процент: " + percent.ToString("0.0") + "%";
            lblGrade.Text = "Оценка: " + grade;

            // Цвет оценки
            if (percent >= 90)
            {
                lblGrade.ForeColor = Color.FromArgb(123, 201, 168); // зелёный
                lblGrade.Text = "🏆 Оценка: " + grade;
            }
            else if (percent >= 75)
            {
                lblGrade.ForeColor = Color.FromArgb(107, 154, 196); // синий
                lblGrade.Text = "👍 Оценка: " + grade;
            }
            else if (percent >= 50)
            {
                lblGrade.ForeColor = Color.FromArgb(245, 190, 123); // оранжевый
                lblGrade.Text = "📚 Оценка: " + grade;
            }
            else
            {
                lblGrade.ForeColor = Color.FromArgb(244, 166, 166); // красный
                lblGrade.Text = "⚠️ Оценка: " + grade;
            }

            // Большая цифра процента
            lblBigPercent.Text = percent.ToString("0") + "%";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnResults_Click(object sender, EventArgs e)
        {
            Form2 resultsForm = new Form2();
            resultsForm.ShowDialog();
        }
    }
}