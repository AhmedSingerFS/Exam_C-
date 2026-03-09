using System;
using static Exam.Program;

namespace Exam
{
    internal partial class Program
    {
        static void Main()
        {
            Subject oop = new Subject("OOP");

            Student s1 = new Student("Ahmed");
            Student s2 = new Student("Ali");

            QuestionList qList = new QuestionList("OOP_Questions.txt");

            TrueFalseQuestion q1 = new TrueFalseQuestion("C# is OOP?", 2);
            ChooseOneQuestion q2 = new ChooseOneQuestion("Which is .NET language?", 3);

            q2.Answers.Add(new Answer(1, "C"));
            q2.Answers.Add(new Answer(2, "C#"));
            q2.Answers.Add(new Answer(3, "HTML"));

            qList.Add(q1);
            qList.Add(q2);

            PracticeExam practice = new PracticeExam(30, 2, oop, qList);
            FinalExam finalExam = new FinalExam(30, 2, oop, qList);

         
            practice.ExamStarted += s1.OnExamStarted;
            practice.ExamStarted += s2.OnExamStarted;
             
            practice.QuestionAnswerDictionary.Add(q1, new Answer(2, "True"));
            practice.QuestionAnswerDictionary.Add(q2, new Answer(2, "C#"));

            Console.WriteLine("1- Practice  2- Final");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
                practice.ShowExam();
            else
                finalExam.ShowExam();
        }
        public enum ExamMode
        {
            Queued,
            Starting,
            Finished
        }
}
}
