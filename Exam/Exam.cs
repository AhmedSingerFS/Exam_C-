using System;
using System.Collections.Generic;
using static Exam.Program;

namespace Exam
{
    internal partial class Program
    {
   

public abstract class Exam : ICloneable, IComparable<Exam>
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Subject Subject { get; set; }
        public ExamMode Mode { get; private set; }

        public Dictionary<Question, Answer> QuestionAnswerDictionary { get; set; }

        // Event
        public event EventHandler<ExamEventArgs> ExamStarted;

        protected Exam(int time, int numberOfQuestions, Subject subject)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Subject = subject;
            Mode = ExamMode.Queued;

            QuestionAnswerDictionary = new Dictionary<Question, Answer>();
        }

        protected void ChangeMode(ExamMode newMode)
        {
            Mode = newMode;

            if (Mode == ExamMode.Starting)
                OnExamStarted();
        }

        protected virtual void OnExamStarted()
        {
            ExamStarted?.Invoke(this, new ExamEventArgs(Subject.Name));
        }

        public abstract void ShowExam();

        // ICloneable
        public object Clone()
        {
            return MemberwiseClone();
        }

        // IComparable
        public int CompareTo(Exam other)
        {
            return Time.CompareTo(other.Time);
        }

        public override string ToString()
        {
            return $"{Subject} Exam | Time: {Time} min | Questions: {NumberOfQuestions}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Exam e)
                return Subject.Name == e.Subject.Name && Time == e.Time;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Subject.Name, Time);
        }
    }
}
}
