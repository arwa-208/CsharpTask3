namespace CsharpTask3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("How many numbers do you want to enter?");
            int count = int.Parse(Console.ReadLine());

            float smallest;

            Console.WriteLine("Enter number 1:");
            smallest = float.Parse(Console.ReadLine());

            for (int i = 2; i <= count; i++)
            {
                Console.WriteLine("Enter number" + i + ":");
                float number = float.Parse(Console.ReadLine());

                if (number < smallest)

                {
                    smallest = number;


                }

            }
            Console.WriteLine("The smallest number is:" + smallest);







        }
    }
}
