using System;

namespace Exam
{
    internal partial class Program
    {
        public class ChooseOneQuestion : Question
        {
            public ChooseOneQuestion(string body, int marks) : base("Choose One Question", body, marks) { }
 
            public override void ShowQuestion()
            {
                Console.WriteLine(ToString());
                Console.WriteLine(Answers);
            }
        }
    }
}
