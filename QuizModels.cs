using System;
using System.Collections.Generic;

namespace QuizSystemUI
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public Dictionary<string, string> Options { get; set; }
        public string CorrectAnswer { get; set; }
    }

    public class Lecture
    {
        public string Subject { get; set; }
        public int LectureNumber { get; set; }
        public List<Question> Questions { get; set; }
    }

    public class Score
    {
        public string StudentName { get; set; }
        public string StudentYear { get; set; }
        public string StudentSection { get; set; }
        public string Subject { get; set; }
        public int LectureNumber { get; set; }
        public int Correct { get; set; }
        public int Total { get; set; }
        public List<int> WrongQuestions { get; set; }
        public DateTime Date { get; set; }

        public Score()
        {
           
            StudentName = StudentInfoForm.StudentName;
            StudentYear = StudentInfoForm.StudentYear;
            StudentSection = StudentInfoForm.StudentSection;
            WrongQuestions = new List<int>();
        }
    }
}