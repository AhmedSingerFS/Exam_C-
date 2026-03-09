using System;

namespace Exam
{
    internal partial class Program
    {
        public class ExamEventArgs : EventArgs
    {
        public string SubjectName { get; }

        public ExamEventArgs(string subjectName)
        {
            SubjectName = subjectName;
        }
    }
}
}
