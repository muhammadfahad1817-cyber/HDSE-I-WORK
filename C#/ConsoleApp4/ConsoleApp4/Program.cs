namespace ConsoleApp4
{


    //class Student
    //{
    //    private string name;
    //    private int age;

    //    public string Name
    //    {
    //        get { return name; }
    //        set { name = value; }
    //    }

    //    public int MyAge
    //    {
    //        get { return age; }
    //        set
    //        {
    //            if (value > 0)
    //            {
    //                age = value;
    //            }
    //            else
    //            {
    //                age = 1;
    //            }
    //        }
    //    }
    //}

    //class Student
    //{
    //    private string name;

    //    public string Name { get; set; }

    //    //public string Name {
    //    //    get { return name; }
    //    //    set { name = value; }
    //    //}
    //}


    class Car
    {
        public string brand;
        public string color;

        public void Drive()
        {
            Console.WriteLine("Brand is : " + brand);
            Console.WriteLine("color is : " + color);
        }
}

// make a class courses and maek three variable in this class 1



    internal class Program
    {

        static void Main(string[] args)
        {
            Car carOne = new Car();
            carOne.brand = "Honda";
            carOne.color = "Black";
            carOne.Drive();

            Console.WriteLine(carOne.brand);
        }

        class Courses
        {
            public string courseName;
            public int creditHours;
            public double fee;
        }
        //static void Main(string[] args)
        //{
        //    Student std = new Student();
        //    std.Name = "Ali";

        //    Console.WriteLine(std);
    }

        //class Student
        //{
        //    private double contact;
        //    private string message;

        //    public double Contact
        //    {
        //        get { return contact; }
        //        set { contact = value; }
        //    }

        //    public string Message
        //    {
        //        get { return message; }
        //        set { message = value; }
        //    }
        //}
        //internal class Program
        //{


        //    static void Main(string[] args)
        //    {
        //        Student s1 = new Student();

        //        s1.Contact = 033244412310;
        //        s1.Message = "How are you";

        //        Console.WriteLine("Student Contact : " + s1.Contact);
        //        Console.WriteLine("Student Message : " + s1.Message);
        //    }

        // Method with return type (int)
        //static int AddNumbers(int a, int b)
        //{
        //    return a + b;
        //}

        //// Method with void (no return value)
        //static void PrintMessage()
        //{
        //    Console.WriteLine("Hello, this is a void method!");
        //}

        //static void Main(string[] args)
        //{
        //    int sum = AddNumbers(5, 10); // calling method with return type
        //    Console.WriteLine("Sum = " + sum);

        //    PrintMessage(); // calling void method

        //}

        // Method with parameter
        //static void Greet(string name)
        //{
        //    Console.WriteLine("Hello " + name);
        //}

        // Method without parameter
        //static void SayHi()
        //{
        //    Console.WriteLine("Hi there!");
        //}

        //static void Main(string[] args)
        //{
        //    Console.WriteLine("Hello, World!");

        //    // Call methods
        //    Greet("Ali");   // Passing parameter
        //    SayHi();        // No parameter
        //}


        //class Calculator
        //{
        // Static method
        //public static int Add(int a, int b)
        //{
        //    return a + b;
        //}

        // Non-static method
        //    public int Multiply(int a, int b)
        //    {
        //        return a * b;
        //    }
        //}

        //static void Main(string[] args)
        //{
        //    // Call static method (no object needed)
        //    int sum = Calculator.Add(3, 4);
        //    Console.WriteLine("Sum = " + sum);

        //    // Call non-static method (object needed)
        //    Calculator calc = new Calculator();
        //    int product = calc.Multiply(3, 4);
        //    Console.WriteLine("Product = " + product);

        //}

        // Method with 2 int parameters
        //static int Add(int a, int b)
        //{
        //    return a + b;
        //}

        //// Method with 3 int parameters
        //static int Add(int a, int b, int c)
        //{
        //    return a + b + c;
        //}

        // Method with double parameters
        //static double Add(double a, double b)
        //{
        //    return a + b;
        //}


        //static void Main(string[] args)
        //{
        //    Console.WriteLine(Add(5, 10));        // Calls 2-int version
        //    Console.WriteLine(Add(5, 10, 15));    // Calls 3-int version
        //    Console.WriteLine(Add(2.5, 3.5));     // Calls double version
        //}





    }




