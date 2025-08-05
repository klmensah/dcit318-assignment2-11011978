using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Inheritance ---");
        Animal genericAnimal = new Animal();
        Animal dog = new Dog();
        Animal cat = new Cat();

        genericAnimal.MakeSound();
        dog.MakeSound();
        cat.MakeSound();

        Console.WriteLine("\n--- Abstract Classes ---");
        Shape circle = new Circle(5);
        Shape rectangle = new Rectangle(4, 6);

        Console.WriteLine($"Circle area: {circle.GetArea():F2}");
        Console.WriteLine($"Rectangle area: {rectangle.GetArea():F2}");

        Console.WriteLine("\n--- Interfaces ---");
        IMovable car = new Car();
        IMovable bicycle = new Bicycle();

        car.Move();
        bicycle.Move();

        // 👇 Add this line to prevent the console from closing
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
