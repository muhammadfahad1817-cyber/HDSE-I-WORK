using System;
using System.Threading.Channels;

namespace myapp;

//class Person
//{
//    String email;
//    int password;

//    // constructor
//    public Person(string email, int password)
//    {
//        this.email = email;
//        this.password = password;
//    }

//    public void Display()
//    {
//        Console.WriteLine(email);
//        Console.WriteLine(password);

//    }

//}


//class Person
//{
//    string name;
//    int age;
//    string email;
//    int password;

//    // Constructor
//    public Person(string name, int age, string email, int password)
//    {
//        this.name = name;
//        this.age = age;
//        this.email = email;
//        this.password = password;
//    }

//    // Display Method
//    public void Display()
//    {
//        Console.WriteLine("Name: " + name);
//        Console.WriteLine("Age: " + age);
//        Console.WriteLine("Email: " + email);
//        Console.WriteLine("Password: " + password);
//    }
//}

class parent
{
    public void house()
    {
        Console.WriteLine("This is parent house");
    }
}


class child : parent
{
    public void bike()
    {
        Console.WriteLine("This is child bike");
    }
}

internal class Program
{
    static void Main(string[] args)
    {
        //Person per = new Person("Ali@gmail.com", 22222);
        //per.Display();

        //Person per = new Person("Ali", 22, "Ali@gmail.com", 22222);

        //per.Display();


        //parent per = new parent();
        //per.house();


        child ch = new child();
        ch.bike();
        ch.house();
    }
}


