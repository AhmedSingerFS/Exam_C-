using System;

namespace Exam
{
    internal partial class Program
    {
        public class PracticeExam : Exam
    {
        public QuestionList Questions { get; set; }

        public PracticeExam(int time, int numberOfQuestions, Subject subject, QuestionList questions)
            : base(time, numberOfQuestions, subject)
        {
            Questions = questions;
        }

        public override void ShowExam()
        {
            ChangeMode(ExamMode.Starting);

            Console.WriteLine("=== Practice Exam ===");
            foreach (Question q in Questions)
            {
                q.ShowQuestion();
                Console.WriteLine();
            }

            ChangeMode(ExamMode.Finished);

            Console.WriteLine("Correct Answers:");
            foreach (var item in QuestionAnswerDictionary)
            {
                Console.WriteLine($"{item.Key.Body} → {item.Value}");
            }
        }
    }
}
}
