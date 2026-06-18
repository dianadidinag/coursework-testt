using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CourseWork
{
    public partial class TestForm : Form
    {
        private readonly string _studentName;
        private readonly List<Question> _questions = new List<Question>();
        private readonly int[] _userAnswers;
        private int _currentIndex = 0;
        private int _timeLeft = 120; // 2 минуты

        public TestForm(string studentName)
        {
            InitializeComponent();
            _studentName = studentName;
            _userAnswers = new int[20];
            for (int i = 0; i < _userAnswers.Length; i++)
            {
                _userAnswers[i] = -1;
            }

            FillQuestions();

            timer1.Interval = 1000;
            timer1.Start();
            ShowCurrentQuestion();
        }

        private void FillQuestions()
        {
            _questions.Add(new Question { Text = "Какое устройство выполняет обработку информации?", Answer1 = "Монитор", Answer2 = "Процессор", Answer3 = "Принтер", Answer4 = "Клавиатура", CorrectIndex = 2 });
            _questions.Add(new Question { Text = "Какая система счисления используется компьютером?", Answer1 = "Десятичная", Answer2 = "Восьмеричная", Answer3 = "Двоичная", Answer4 = "Шестнадцатеричная", CorrectIndex = 3 });
            _questions.Add(new Question { Text = "Что такое алгоритм?", Answer1 = "Графический объект", Answer2 = "Последовательность действий", Answer3 = "Файл", Answer4 = "Устройство", CorrectIndex = 2 });
            _questions.Add(new Question { Text = "Как называется устройство долговременного хранения данных?", Answer1 = "RAM", Answer2 = "Кэш", Answer3 = "Жесткий диск", Answer4 = "Процессор", CorrectIndex = 3 });
            _questions.Add(new Question { Text = "Что такое операционная система?", Answer1 = "Комплект драйверов", Answer2 = "Система управления компьютером", Answer3 = "Текстовый редактор", Answer4 = "Антивирус", CorrectIndex = 2 });
            _questions.Add(new Question { Text = "Какой язык используется в WinForms?", Answer1 = "Python", Answer2 = "C#", Answer3 = "HTML", Answer4 = "PHP", CorrectIndex = 2 });
            _questions.Add(new Question { Text = "Что такое RAM?", Answer1 = "Оперативная память", Answer2 = "Видеокарта", Answer3 = "Процессор", Answer4 = "SSD", CorrectIndex = 1 });
            _questions.Add(new Question { Text = "Для чего используется компилятор?", Answer1 = "Для удаления файлов", Answer2 = "Для перевода программы в машинный код", Answer3 = "Для подключения к интернету", Answer4 = "Для создания таблиц", CorrectIndex = 2 });
            _questions.Add(new Question { Text = "Что такое база данных?", Answer1 = "Программа для игр", Answer2 = "Структурированное хранилище информации", Answer3 = "Операционная система", Answer4 = "Компилятор", CorrectIndex = 2 });
            _questions.Add(new Question { Text = "Как называется минимальная единица информации?", Answer1 = "Байт", Answer2 = "Бит", Answer3 = "Килобайт", Answer4 = "Мегабайт", CorrectIndex = 2 });
            _questions.Add(new Question { Text = "Какой тип данных используется для хранения целых чисел в C#?", Answer1 = "string", Answer2 = "bool", Answer3 = "int", Answer4 = "char", CorrectIndex = 3 });
            _questions.Add(new Question { Text = "Какой оператор используется для условия в C#?", Answer1 = "for", Answer2 = "if", Answer3 = "while", Answer4 = "switch", CorrectIndex = 2 });
            _questions.Add(new Question { Text = "Что такое цикл?", Answer1 = "Повторение набора команд", Answer2 = "Тип файла", Answer3 = "Команда вывода", Answer4 = "Метод сортировки", CorrectIndex = 1 });
            _questions.Add(new Question { Text = "Что делает оператор = в C#?", Answer1 = "Сравнивает", Answer2 = "Присваивает значение", Answer3 = "Удаляет данные", Answer4 = "Выводит текст", CorrectIndex = 2 });
            _questions.Add(new Question { Text = "Как называется ошибка в программе?", Answer1 = "Блок", Answer2 = "Баг", Answer3 = "Модуль", Answer4 = "Класс", CorrectIndex = 2 });
            _questions.Add(new Question { Text = "Что такое IDE?", Answer1 = "Интегрированная среда разработки", Answer2 = "База данных", Answer3 = "Процессор", Answer4 = "Антивирус", CorrectIndex = 1 });
            _questions.Add(new Question { Text = "Какой элемент WinForms используется для кнопки?", Answer1 = "Label", Answer2 = "TextBox", Answer3 = "Button", Answer4 = "Timer", CorrectIndex = 3 });
            _questions.Add(new Question { Text = "Для чего нужен Timer в WinForms?", Answer1 = "Для хранения файлов", Answer2 = "Для отсчета времени", Answer3 = "Для вывода текста", Answer4 = "Для работы с изображениями", CorrectIndex = 2 });
            _questions.Add(new Question { Text = "Что такое массив?", Answer1 = "Набор однотипных данных", Answer2 = "Операционная система", Answer3 = "Файл", Answer4 = "Устройство", CorrectIndex = 1 });
            _questions.Add(new Question { Text = "Какой метод используется для вывода сообщения в WinForms?", Answer1 = "Console.Write", Answer2 = "MessageBox.Show", Answer3 = "Print", Answer4 = "Input", CorrectIndex = 2 });
        }

        private void ShowCurrentQuestion()
        {
            if (_currentIndex < 0 || _currentIndex >= _questions.Count) return;

            Question q = _questions[_currentIndex];
            lblQuestion.Text = q.Text;
            rb1.Text = q.Answer1;
            rb2.Text = q.Answer2;
            rb3.Text = q.Answer3;
            rb4.Text = q.Answer4;

            // Обновляем прогресс
            lblProgress.Text = "Вопрос " + (_currentIndex + 1) + " из " + _questions.Count;
            lblRemaining.Text = "Осталось вопросов: " + (_questions.Count - _currentIndex - 1);

            rb1.Checked = false;
            rb2.Checked = false;
            rb3.Checked = false;
            rb4.Checked = false;

            if (_userAnswers[_currentIndex] == 1) rb1.Checked = true;
            else if (_userAnswers[_currentIndex] == 2) rb2.Checked = true;
            else if (_userAnswers[_currentIndex] == 3) rb3.Checked = true;
            else if (_userAnswers[_currentIndex] == 4) rb4.Checked = true;

            progressBar1.Maximum = _questions.Count;
            progressBar1.Value = _currentIndex + 1;

            btnBack.Enabled = _currentIndex > 0;
            btnNext.Enabled = _currentIndex < _questions.Count - 1;
        }

        private void SaveCurrentAnswer()
        {
            if (rb1.Checked) _userAnswers[_currentIndex] = 1;
            else if (rb2.Checked) _userAnswers[_currentIndex] = 2;
            else if (rb3.Checked) _userAnswers[_currentIndex] = 3;
            else if (rb4.Checked) _userAnswers[_currentIndex] = 4;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            SaveCurrentAnswer();
            if (_currentIndex > 0)
            {
                _currentIndex--;
                ShowCurrentQuestion();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            SaveCurrentAnswer();
            if (_currentIndex < _questions.Count - 1)
            {
                _currentIndex++;
                ShowCurrentQuestion();
            }
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            SaveCurrentAnswer();
            DialogResult result = MessageBox.Show("Завершить тест?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                timer1.Stop();
                FinishTest();
            }
        }

        private void FinishTest()
        {
            int correct = 0;
            for (int i = 0; i < _questions.Count; i++)
            {
                if (_userAnswers[i] == _questions[i].CorrectIndex)
                    correct++;
            }

            double percent = Math.Round((double)correct / _questions.Count * 100, 1);
            string grade = percent >= 90 ? "Отлично" : percent >= 75 ? "Хорошо" : percent >= 50 ? "Удовл." : "Неуд.";

            // Сохраняем результат
            string resultText = "Студент: " + _studentName + "\nПравильно: " + correct + "/" + _questions.Count + "\nПроцент: " + percent + "%\nОценка: " + grade;
            string line = DateTime.Now.ToString("dd.MM.yyyy HH:mm") + " | " + resultText.Replace("\n", " ");
            File.AppendAllText("results.txt", line + Environment.NewLine);

            // Показываем красивую форму результата
            ResultShowForm resultForm = new ResultShowForm(_studentName, correct, _questions.Count, percent, grade);
            resultForm.FormClosed += (s, args) => this.Close();
            this.Hide();
            resultForm.ShowDialog();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _timeLeft--;
            if (_timeLeft <= 0)
            {
                timer1.Stop();
                MessageBox.Show("Время вышло!", "Таймер", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                FinishTest();
                return;
            }

            int min = _timeLeft / 60;
            int sec = _timeLeft % 60;
            lblTimer.Text = " " + min.ToString("00") + ":" + sec.ToString("00");

            if (_timeLeft <= 30)
                lblTimer.ForeColor = Color.FromArgb(244, 166, 166); // красный
            else if (_timeLeft <= 60)
                lblTimer.ForeColor = Color.FromArgb(245, 190, 123); // оранжевый
            else
                lblTimer.ForeColor = Color.White;
        }
    }
}