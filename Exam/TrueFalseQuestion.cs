using System;

namespace Exam
{
    internal partial class Program
    {
        public class TrueFalseQuestion : Question
        {
            public TrueFalseQuestion(string body, int marks) : base("True | False Question", body, marks)

            {
                Answers.Add(new Answer(1, "True"));
                Answers.Add(new Answer(2, "False"));
            }
            public override void ShowQuestion()
            {
                Console.WriteLine(ToString());
                Console.WriteLine(Answers);
            }
        }
    }
}
