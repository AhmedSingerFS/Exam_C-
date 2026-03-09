using System.Collections.Generic;
using System.Text;

namespace Exam
{
    internal partial class Program
    {
        public class AnswerList : List<Answer>
    {
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            foreach (Answer answer in this)
            {
                sb.AppendLine(answer.ToString());
            }

            return sb.ToString();
        }
    }
}
}
