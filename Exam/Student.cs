using System;

namespace Exam
{
    internal partial class Program
    {
        public class Student
    {
        public string Name { get; set; }

        public Student(string name)
        {
            Name = name;
        }

        // Event Handler
        public void OnExamStarted(object sender, ExamEventArgs e)
        {
            Console.WriteLine($"📢 Student {Name} notified: Exam for {e.SubjectName} has started");
        }
    }
}
}
