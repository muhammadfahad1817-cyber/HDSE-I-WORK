using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            //Console.WriteLine("Hello, World!");

            //Console.WriteLine("Enter your name");
            //string name = Console.ReadLine();

            //Console.WriteLine("Enter your Batch Code");
            //string batchCode = Console.ReadLine();

            //Console.WriteLine("your name is: " + name + " your Batch code is : " + batchCode);


            //            Console.WriteLine("enter Name");
            //            string name = Console.ReadLine();

            //            Console.WriteLine("enter english marks");
            //            int eng = Convert.ToInt32(Console.ReadLine());

            //            Console.WriteLine("enter Urdu marks");
            //            int urdu = Convert.ToInt32(Console.ReadLine());

            //            Console.WriteLine("enter Total marks");
            //            int total = Convert.ToInt32(Console.ReadLine());


            //            Console.WriteLine(name);
            //            Console.WriteLine(eng);
            //            Console.WriteLine(urdu);
            //            Console.WriteLine(total);

            //            int obt_marks = eng + urdu;
            //       double per =(Convert.ToDouble(obt_marks) /total) * 100;

            //Console.WriteLine(" The total marks of " + name + " is " + total + " and his percentage is " + Math.Round(per, 2));

            //Console.WriteLine("===== SALARY TAX CALCULATOR =====");

            //Console.WriteLine("Enter Your Name:");
            //string name = Console.ReadLine();

            //Console.WriteLine("Enter Your Monthly Salary:");
            //double salary = Convert.ToDouble(Console.ReadLine());

            //double annualSalary = salary * 12;
            //double annualTax = 0;
            //double taxRate = 0;

            //if (annualSalary <= 600000)
            //{
            //    taxRate = 0;
            //    annualTax = 0;
            //}
            //else if (annualSalary <= 1200000)
            //{
            //    taxRate = 1;
            //    annualTax = (annualSalary - 600000) * taxRate / 100;
            //}
            //else if (annualSalary <= 2200000)
            //{
            //    taxRate = 11;
            //    annualTax = 6000 + (annualSalary - 1200000) * taxRate / 100;
            //}
            //else if (annualSalary <= 3200000)
            //{
            //    taxRate = 20;
            //    annualTax = 116000 + (annualSalary - 2200000) * taxRate / 100;
            //}
            //else if (annualSalary <= 4100000)
            //{
            //    taxRate = 25;
            //    annualTax = 316000 + (annualSalary - 3200000) * taxRate / 100;
            //}
            //else if (annualSalary <= 5600000)
            //{
            //    taxRate = 29;
            //    annualTax = 541000 + (annualSalary - 4100000) * taxRate / 100;
            //}
            //else if (annualSalary <= 7000000)
            //{
            //    taxRate = 32;
            //    annualTax = 976000 + (annualSalary - 5600000) * taxRate / 100;
            //}
            //else
            //{
            //    taxRate = 35;
            //    annualTax = 1424000 + (annualSalary - 7000000) * taxRate / 100;
            //}

            //double monthlyTax = annualTax / 12;
            //double remainingSalary = salary - monthlyTax;

            //Console.WriteLine("\n===== TAX DETAILS =====");

            //Console.WriteLine("Employee Name: " + name);
            //Console.WriteLine("Monthly Salary: Rs. " + salary);
            //Console.WriteLine("Annual Salary: Rs. " + annualSalary);
            //Console.WriteLine("Tax Rate: " + taxRate + "%");
            //Console.WriteLine("Annual Tax: Rs. " + Math.Round(annualTax));
            //Console.WriteLine("Monthly Tax: Rs. " + Math.Round(monthlyTax));
            //Console.WriteLine("Salary After Tax: Rs. " + Math.Round(remainingSalary));

            //Console.ReadLine();



            //Console.WriteLine("Enter Your Percentage:");
            //double percentage = Convert.ToDouble(Console.ReadLine());

            //if (percentage < 0 || percentage > 100)
            //{
            //    Console.WriteLine("Invalid Percentage");
            //}
            //else
            //{
            //    switch ((int)percentage / 10)
            //    {
            //        case 10:
            //        case 9:
            //        case 8:
            //            Console.WriteLine("A+1 Grade");
            //            break;

            //        case 7:
            //            Console.WriteLine("A Grade");
            //            break;

            //        case 6:
            //            Console.WriteLine("B Grade");
            //            break;

            //        case 5:
            //            Console.WriteLine("C Grade");
            //            break;

            //        case 4:
            //            Console.WriteLine("D Grade");
            //            break;

            //        default:
            //            Console.WriteLine("Fail");
            //            break;
            //    }
            //}

            //Create arraylist
            ArrayList list = new ArrayList();

            //Add items
            list.Add(100);
            list.Add("Hello");
            list.Add(3.14);
            list.Add("2511G2");

            //Display items
            Console.WriteLine("Arraylist Elements:");
            foreach(var item in list)
            {
                Console.WriteLine(item);
            }

        }
    }
}
