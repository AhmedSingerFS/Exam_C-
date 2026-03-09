using System;

namespace Exam
{
    internal partial class Program
    {
        public class FinalExam : Exam
    {
        public QuestionList Questions { get; set; }

        public FinalExam(int time, int numberOfQuestions, Subject subject, QuestionList questions)
            : base(time, numberOfQuestions, subject)
        {
            Questions = questions;
        }

        public override void ShowExam()
        {
            ChangeMode(ExamMode.Starting);

            Console.WriteLine("=== Final Exam ===");
            foreach (Question q in Questions)
            {
                q.ShowQuestion();
                Console.WriteLine();
            }

            ChangeMode(ExamMode.Finished);
        }
    }
}
}
