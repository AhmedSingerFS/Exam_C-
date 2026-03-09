using System;

namespace Exam
{
    internal partial class Program
    {
        public abstract class Question
        {
            public string Header { get; set; }
            public string Body { get; set; }
            public int Marks { get; set; }
            public AnswerList Answers { get; set; }

      
            protected Question(string header, string body, int marks)
            {
                Header = header;
                Body = body;
                Marks = marks;
                Answers = new AnswerList();
            }
            protected Question() : this(string.Empty, string.Empty, 0)
            {
            }

            public abstract void ShowQuestion();

            public override string ToString()
            {
                return $"{Header}\n{Body}\nMarks: {Marks}";
            }

            public override bool Equals(object obj)
            {
                if (obj is Question q)
                    return Body == q.Body && Header == q.Header;

                return false;
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(Header, Body);
            }
        }
    }
}
