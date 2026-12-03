namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //Console.WriteLine("Hello, World!");

            //Console.WriteLine("Enter your name");
            //string name = Console.ReadLine();

            //Console.WriteLine("Enter your Batch Code");
            //string batchCode = Console.ReadLine();

            //Console.WriteLine("your name is: " + name + " your Batch code is : " + batchCode);


            Console.WriteLine("enter Name");
            string name = Console.ReadLine();

            Console.WriteLine("enter english marks");
            int eng = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("enter Urdu marks");
            int urdu = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("enter Total marks");
            int total = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine(name);
            Console.WriteLine(eng);
            Console.WriteLine(urdu);
            Console.WriteLine(total);

            int obt_marks = eng + urdu;
       double per =(Convert.ToDouble(obt_marks) /total) * 100;

Console.WriteLine(" The total marks of " + name + " is " + total + " and his percentage is " + Math.Round(per, 2));
          

 
        }
    }
}
