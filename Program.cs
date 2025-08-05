using System;

class Program
{
    static void Main()
    {
        // Inheritance
        Console.WriteLine("--- Inheritance ---");
        Animal genericAnimal = new Animal();
        Animal dog = new Dog();
        Animal cat = new Cat();

        genericAnimal.MakeSound(); // Some generic sound
        dog.MakeSound();           // Bark
        cat.MakeSound();           // Meow

        // Abstraction
        Console.WriteLine("\n--- Abstract Classes ---");
        Shape circle = new Circle(5);
        Shape rectangle = new Rectangle(4, 6);

        Console.WriteLine($"Circle area: {circle.GetArea():F2}");
        Console.WriteLine($"Rectangle area: {rectangle.GetArea():F2}");

        // Interfaces
        Console.WriteLine("\n--- Interfaces ---");
        IMovable car = new Car();
        IMovable bicycle = new Bicycle();

        car.Move();     // Car is moving
        bicycle.Move(); // Bicycle is moving
    }
}
