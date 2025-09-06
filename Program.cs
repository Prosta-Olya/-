using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Вводная_практическая_работа
{
    public class Student //10
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                List<string> students = new List<string>();
                string name;
                for (int i = 0; i < 3; i++) //1
                {
                    Console.WriteLine("Введите имя студента");
                    name = Console.ReadLine();
                    students.Add(name);
                }
                Console.WriteLine($"Количество студентов: {students.Count}");
                Console.WriteLine("Список всех студентов:");
                foreach (string student in students)
                {
                    Console.WriteLine(student);
                }
                Console.WriteLine("Введите число студентов в списке"); //2
                int num = Convert.ToInt32(Console.ReadLine()); //3
                int age;
                List<Student> students1 = new List<Student>();
                if (num > 0)
                {
                    for (int i = 0; i < num; i++)
                    {
                        Console.WriteLine("Введите имя студента");
                        name = Console.ReadLine();
                        Console.WriteLine("Введите возраст студента");
                        age = Convert.ToInt32(Console.ReadLine());
                        if (age >= 15)
                        {
                            students1.Add(new Student(name, age));
                        }
                        else
                        {
                            Console.WriteLine("Студент не может быть младше 15 лет");
                        }
                    }
                    age = 0; //4
                    int age1 = int.MaxValue;
                    string name1 = "";
                    name = "";
                    for (int i = 0; i < students1.Count; i++)
                    {
                        if (students1[i].Age > age)
                        {
                            age = students1[i].Age;
                            name = students1[i].Name;
                        }
                        if (students1[i].Age < age1)
                        {
                            age1 = students1[i].Age;
                            name1 = students1[i].Name;
                        }
                    }
                    Console.WriteLine($"Самый младший студент: {name1}, его возраст {age1}");
                    Console.WriteLine($"Самый старший студент: {name}, его возраст {age}");
                    int sum = 0; //5
                    for (int i = 0; i < students1.Count; i++)
                    {
                        sum += students1[i].Age;
                    }
                    double sr = (double)sum / students1.Count;
                    Console.WriteLine($"Средний возраст группы: {sr}");
                    File.WriteAllText("file.txt", $"Средний возраст группы: {sr}"); //6
                    Console.WriteLine("Если хотите прекратить заполнение списка студентов, введите слово стоп"); //7
                    string end = Console.ReadLine();
                    while (end != "стоп")
                    {
                        Console.WriteLine("Введите имя студента");
                        name = Console.ReadLine();
                        Console.WriteLine("Введите возраст студента");
                        age = Convert.ToInt32(Console.ReadLine());
                        if (age >= 15)
                        {
                            students1.Add(new Student(name, age));
                            Console.WriteLine("Если хотите закончить, введите слово стоп");
                            end = Console.ReadLine();
                        }
                        else
                        {
                            Console.WriteLine("Студент не может быть младше 15 лет");
                            Console.WriteLine("Если хотите закончить, введите слово стоп");
                            end = Console.ReadLine();
                        }
                    }
                    var sorted = students1.OrderBy(s => s.Name).ToList(); //8
                    Console.WriteLine("Список студентов в алфавитном порядке:");
                    foreach (var s in sorted)
                    {
                        Console.WriteLine($"{s.Name}, {s.Age}");
                    }
                    Console.WriteLine("Введите имя студента для поиска:"); //9
                    string search = Console.ReadLine();
                    bool found = false;
                    for(int i = 0; i < students1.Count; i++)
                    {
                        if (students1[i].Name == search)
                        {
                            Console.WriteLine($"{students1[i].Age}");
                            found = true;
                            break;
                        }
                    }
                    if (found!= true)
                    {
                        Console.WriteLine("Студент с таким именем не найден");
                    }
                }
                else
                {
                    Console.WriteLine("Число студентов в списке не может быть отрицательным или нулевым");
                }
                Console.ReadLine();
            }
            catch
            {
                Console.WriteLine("Некорректный ввод данных");
            }
        }
    }
}
