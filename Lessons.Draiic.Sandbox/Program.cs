using System.Numerics;

namespace Lessons.Draiic.Sandbox;

public static class Program
{
    static void Main(string[] args)
    {
        var myDog = new Dog();
        var dog2 = new Dog();

        dynamic x = new Dog();

        myDog.Breed = "Swedish something something";
        myDog.Energy = 32;
        
        dog2.Breed = "xxas";

        myDog.Walk(new Vector3(3, 3, 3));

        MyStruct xx = new();
        
        myDog.Bark();
        Dog.X = 3;

        int myVar2;
        Console.WriteLine(myVar2);

        if (CheckIfImPaid("", "", out var paidAm))
        {
            Console.WriteLine($"I was paid!: {paidAm}");
        }
        else Console.WriteLine($"Another day, another L");
        
        var success = Test1(out myVar2);
        Console.WriteLine(myVar2);
    }

    public static bool CheckIfImPaid(string ccNum, out double paidAmount)
    {
        // ... ccNum
        // ... id

        var wasPaid = true;
        if (wasPaid)
        {
            paidAmount = 231;
            return true;
        }
        else
        {
            paidAmount = 0;
            return false;
        }
    }
}

public struct MyStruct
{
    
}

public class Dog
{
    public static float X;
    
    public string Breed { get; set; }
    public Vector3 Position { get; set; }

    public float Energy
    {
        get;
        set
        {
            Walk(new Vector3(value));
            ;
        }
    }
    
    // MyMethod(int)
    public void MyMethod(int num)
    {
        Console.WriteLine($"I have a number: {num}");
    }

    // MyMethod(float)
    public void MyMethod(float num)
    {
        Console.WriteLine($"I don't have a number!");
    }
    
    public void Bark()
    {
        Vector3 x = new();
        Console.WriteLine(Breed);
        Console.Beep();
        Walk(new Vector3(3));
    }
    
    public void Walk(Vector3 direction)
    {
        Position += direction;
    }
}