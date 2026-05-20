using MainProgram.Tasks;

namespace MainProgram;

class Program
{
    public static async Task Main(string[] args)
    {
        try
        {
            while (true)
            {
                Console.WriteLine("\nChoose task:");
                Console.WriteLine("1. Task 4");
                Console.WriteLine("2. Task 5");
                Console.WriteLine("0. Exit");

                string? input = InputHelpers.StringInput("\nYour choice: ");

                if (int.TryParse(input, out int userChoice))
                {
                    if (userChoice == 0)
                    {
                        Console.WriteLine("\nExitting...");
                        return;
                    }
                    else if (userChoice == 1)
                    {
                        await Task4.Run();
                    }
                    else if (userChoice == 2)
                    {
                        await Task5.Run();
                    }
                    else
                    {
                        Console.WriteLine("\nEnter a digit between 0-2!");
                    }
                }
                else
                {
                    Console.WriteLine("\nEnter a digit!");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex}");
            return;
        }
    }
}