using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_11_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string>();
            List<float> salaries = new List<float>();

            Console.WriteLine("Enter employee names and salaries (enter 'done' to stop):");

            while (true)
            {
                Console.Write("Name: ");
                string name = Console.ReadLine();
                if (name.ToLower() == "done") break;

                Console.Write("Salary: ");
                if (float.TryParse(Console.ReadLine(), out float salary))
                {
                    names.Add(name);
                    if (salary < 15000) salary += salary * 0.05f;
                    else if (salary <= 30000) salary += salary * 0.03f;
                    salaries.Add(salary);
                }
                else Console.WriteLine("Invalid salary.");
            }

            Console.WriteLine("\nAdjusted Salaries:");
            for (int i = 0; i < names.Count; i++)
            {
                Console.WriteLine($"{names[i]}: {salaries[i]:F2}");
            }

            Console.WriteLine("\nEmployees earning above 25,000:");
            for (int i = 0; i < salaries.Count; i++)
            {
                if (salaries[i] > 25000)
                    Console.WriteLine(names[i]);
            }
        }
    }
}
