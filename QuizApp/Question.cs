using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp
{
    internal class Question(string question, string[] answers, int correctIndex)
    {
        public string QuestionText { get; } = question;
        public string[] Answers { get; } = answers;
        public int CorrectIndex { get; } = correctIndex;
        public bool IsCorrect(int choice) => choice == CorrectIndex;


    }
}
