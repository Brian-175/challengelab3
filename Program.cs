class Program
{
    static void Main(string[] args)
    {
        MainMenu.Menu();
    }
}

class MainMenu
{
    public static void Menu()
    {
        Console.WriteLine("Input a character:");
        string? input = Console.ReadLine();
        char inputChar;
        if (string.IsNullOrEmpty(input))
        {
            inputChar = 'A';
            Console.WriteLine("Invalid input. Character will default to A");
        }
        else
        {
            inputChar = Convert.ToChar(input);
        }
        Console.WriteLine("Input a number for width:");
        int inputWidth = Convert.ToInt32(Console.ReadLine());
        for (int i = inputWidth; i >= 1; i--)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write(inputChar);

            }
            Console.WriteLine();
        }
    }
}

