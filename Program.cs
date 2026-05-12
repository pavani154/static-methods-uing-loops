using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static_methods
{
    internal class Program
    {
        class student
        {
            public static void college()
            {
                string name = "Vignan Institute of College";
                Console.WriteLine("Collegename is:" + name);
                Console.WriteLine("============================");
            }
            public void studentdetails()
            {
                for(int i=1;i<=50;i++)
                {
                    Console.WriteLine("enter  student id:");
                    int id = int.Parse(Console.ReadLine());
                    Console.WriteLine("enter student name:");
                    string name = Console.ReadLine();
                    Console.WriteLine("enter student age:");
                    int age = int.Parse(Console.ReadLine());
                    Console.WriteLine("============================");
                    for (int j = 1; j <= 50; j++)
                    {
                        Console.WriteLine("student id is :" + id);
                        Console.WriteLine("student name is :" + name);
                        Console.WriteLine("student age is :" + age);
                        Console.WriteLine("============================");



                    }
                }

                
               
                


            }
            
        }
        
        static void Main(string[] args)
        {
            student std=new student();
            student.college();
            std.studentdetails();
            
        }
    }
}
