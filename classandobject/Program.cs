using System;

class Program
{
    public int id;
    public string name;
    public int age;
    public string city;

    public void display()
    {
        Console.WriteLine("ID: " + id);
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("City: " + city);
    }

    public static void Main(string[] args)
    {
        Program s1 = new Program();
        s1.id =  101;
        s1.name = "Afsar";
        s1.age = 20;
        s1.city = "Tirupathur";
        s1.display();

        Program s2 = new Program();
        s2.id = 102;
        s2.name = "Velkarthik";
        s2.age = 21;
        s2.city = "Tirupathur";
        s2.display();
    }
}