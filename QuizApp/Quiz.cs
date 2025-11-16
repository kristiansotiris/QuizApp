using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp
{
    internal class Quiz(Question[] questions)
    {
        private Question[] questions = questions;
        private int score = 0;

        public void Start()
        {
            foreach (var question in questions)
            {
                DisplayQuestion(question);
                Console.WriteLine();
            }
        }

        private void DisplayQuestion(Question question)
        {
            Console.WriteLine(question.QuestionText);
            for (int i = 0; i < question.Answers.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {question.Answers[i]}");
            }

            if (GetUserAnswer() == question.CorrectIndex)
            {
                Console.WriteLine("Correct!");
                score++;
            }
            else
            {
                Console.WriteLine($"Wrong! The correct answer was: {question.Answers[question.CorrectIndex]}");
            }

            DisplayScore();
        }

        private int GetUserAnswer()
        {
            Console.Write("Enter the number of your answer: ");
            string input = Console.ReadLine() ?? "";
            int choice = 0;

            while (!int.TryParse(input, out choice) || choice < 1 || choice > questions[0].Answers.Length)
            {
                Console.Write("Invalid input. Please enter a valid answer number: ");
                input = Console.ReadLine() ?? "";
            }
            return choice - 1; // Convert to zero-based index
        }

        private void DisplayScore()
        {
            Console.WriteLine($"Your final score is: {score} out of {questions.Length}");
            double percentage = ((double)score / questions.Length) * 100;

            if (percentage >= 80)
            {
                Console.WriteLine("Excellent work!");
            }
            else if (percentage >= 50)
            {
                Console.WriteLine("Good job, but there's room for improvement.");
            }
            else
            {
                Console.WriteLine("Better luck next time. Keep practicing!");
            }
        }
    }
}   
