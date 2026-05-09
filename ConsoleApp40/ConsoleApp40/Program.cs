using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp40
{
    public class Program
    {
        static void Main(string[] args)
        {
            string dogColor, dogBreed;
            int dogAge;

            Dog dog1;
            dog1 = new Dog();
            Console.WriteLine("Dog1 details...");
            Console.WriteLine(dog1.getColor());
            Console.WriteLine(dog1.getBreed());
            Console.WriteLine(dog1.getAge());

            string userColor;
            Console.Write("Enter a color : ");
            userColor = Console.ReadLine();

            dog1.setColor(userColor);
            Console.WriteLine("Dog1's new color...");
            Console.WriteLine(dog1.getColor());

            Dog dog2;
            dog2 = new Dog();
            Console.WriteLine("Dog2 details...");
            Console.WriteLine(dog2.getColor());
            Console.WriteLine(dog2.getBreed());
            Console.WriteLine(dog2.getAge());

            Dog dog3;
            dog3 = new Dog("black", "Rotteweiller", 2);
            Console.WriteLine("Dog3 details...");
            Console.WriteLine(dog3.getColor());
            Console.WriteLine(dog3.getBreed());
            Console.WriteLine(dog3.getAge());

            Dog dog4;
            Console.Write("What color is this new dog : ");
            dogColor = Console.ReadLine();
            Console.Write("Which breed is this new dog : ");
            dogBreed = Console.ReadLine();
            Console.Write("How old is this new dog : ");
            dogAge = int.Parse(Console.ReadLine());
            
            dog4 = new Dog(dogColor, dogBreed, dogAge);
            Console.WriteLine("Dog4 details...");
            Console.WriteLine(dog4.getColor());
            Console.WriteLine(dog4.getBreed());
            Console.WriteLine(dog4.getAge());
        }

    }
}
