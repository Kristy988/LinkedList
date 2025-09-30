using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 測試專案
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Students students = new Students() { "Leo", "Kristy", "Alex", "Alice", "Bob" };
            //students[0] = "Leo";
            //students[1] = "Kristy";
            //students[2] = "Alex";
            //students[3] = "Alice";
            //students[4] = "Bob";

            //for (int i = 0; i < students.Count; i++)
            //{
            //    Console.WriteLine(students[i]);
            //}


            Stack<int> stack = new Stack<int>();
            foreach (var student in students)
            {
                Console.WriteLine(student);
            }

            Console.ReadKey();
        }
    }
}
