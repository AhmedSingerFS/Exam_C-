using System;

namespace Exam
{
    internal partial class Program
    {
        public class Answer
        {
            public int Id { get; set; }
            public string Text { get; set; }

            public Answer(int id, string text)
            {
                Id = id;
                Text = text;
            }

            // Default Constructor
            //public Answer()
            //{
            //}
            public Answer(int id) : this(id, string.Empty)
            {
            }

            public override string ToString()
            {
                return $"{Id}. {Text}";
            }

            public override bool Equals(object obj)
            {
                if (obj is Answer other)
                    return Id == other.Id && Text == other.Text;

                return false;
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(Id, Text);
            }
        }

    }
}
