using System;

namespace CourseWork
{
    public class Question
    {
        public string Text { get; set; } = string.Empty;
        public string Answer1 { get; set; } = string.Empty;
        public string Answer2 { get; set; } = string.Empty;
        public string Answer3 { get; set; } = string.Empty;
        public string Answer4 { get; set; } = string.Empty;
        public int CorrectIndex { get; set; }
    }
}