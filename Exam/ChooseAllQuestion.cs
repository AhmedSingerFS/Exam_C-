using System;

namespace Exam
{
    internal partial class Program
    {
        public class ChooseAllQuestion : Question
        {
            public ChooseAllQuestion(string body, int marks) : base("Choose All That Apply", body, marks) { }
            public override void ShowQuestion()
            {
                Console.WriteLine(ToString());
                Console.WriteLine(Answers);
            }
        }
    }
}
