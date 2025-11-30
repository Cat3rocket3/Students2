using StudentJsonTxt.Models;
using System.Collections.Generic;

namespace StudentJsonTxt.Repositories
{
    public class StudentRepositoryTxt
    {
        private readonly string _filePath;
        public StudentRepositoryTxt(string filePath = "students.txt")
        {
            _filePath = filePath;
        }

        public void Save(List<Student> students)
        {
            var lines = new List<string>();
            foreach (var s in students)
            {
                lines.Add($"{s.Name};{s.Grade}");
            }
            File.AppendAllLines(_filePath, lines);  // Дописва редове към файл
           // File.WriteAllLines(_filePath, lines); // Презаписва целия файл
        }

        public List<Student> Load()
        {
            var list = new List<Student>();

            if (!File.Exists(_filePath))
                return list;

            //TODO  
            //1.Прочитане на всички редове от файл

           

            string[] lines = File.ReadAllLines(_filePath);

            foreach (string line in lines)
            {
                Console.WriteLine(line);
                string[] parts = line.Split(';');
                string name = parts[0];
                int grade = int.Parse(parts[1]);
                Student student = new Student(name, grade);
                list.Add(student);
            }
            


            //2.Разделяне(Split) по ';'
            //  * Първи елемент - име
            //  * Втори елемент - оценка

            //3.Създаване на Student

            //4.Добавяне в List < Student >

            return list;
        }

      
    }
}
