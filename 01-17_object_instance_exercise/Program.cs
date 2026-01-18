using Classes;

public class Program
{
    static void Main()
    {
        Console.WriteLine("Enter car model: ");
        string model = Console.ReadLine();

        Car car = new Car(model);

        car.Accelerate();
        car.Accelerate();
        car.Brake();
    }
}