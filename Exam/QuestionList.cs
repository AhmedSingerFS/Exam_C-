using System.Collections.Generic;
using System.IO;

namespace Exam
{
    internal partial class Program
    {
        public class QuestionList : List<Question>
    {
        private readonly string filePath;

        public QuestionList(string fileName)
        {
            filePath = fileName;
        }

        public new void Add(Question question)
        {
            
            base.Add(question);

            
            LogQuestion(question);
        }

        private void LogQuestion(Question question)
        {
            using (TextWriter writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine("================================");
                writer.WriteLine(question.ToString());
                writer.WriteLine(question.Answers.ToString());
            }
        }
    }
}
}
