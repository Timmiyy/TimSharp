
 while (true)

{
    ShowMenu();

    int choice = GetChoice();

    if (choice == 5)
        break;

    int num1 = GetNumber("Enter first number: ");
    int num2 = GetNumber("Enter second number: ");

    double result = Calculate(choice, num1, num2);

    Console.WriteLine("Result: " + result);
    Console.WriteLine();
}

// ---------------- METHODS ----------------

static void ShowMenu()
{
    Console.WriteLine("=== SIMPLE CALCULATOR ===");
    Console.WriteLine("1. +");
    Console.WriteLine("2. -");
    Console.WriteLine("3. *");
    Console.WriteLine("4. /");
    Console.WriteLine("5. Exit");
}

static int GetChoice()
{
    Console.Write("Choose an option: ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Invalid choice!");
        return 0;
    }

    return choice;
}

static int GetNumber(string message)
{
    Console.Write(message);

    if (!int.TryParse(Console.ReadLine(), out int number))
    {
        Console.WriteLine("Invalid number!");
        return 0;
    }

    return number;
}

static double Calculate(int choice, int a, int b)
{
    switch (choice)
    {
        case 1: return Add(a, b);
        case 2: return Subtract(a, b);
        case 3: return Multiply(a, b);
        case 4:
            if (b == 0)
            {
                Console.WriteLine("Cannot divide by zero!");
                return 0;
            }
            return Divide(a, b);
        default:
            Console.WriteLine("Invalid operation!");
            return 0;
    }
}

static int Add(int a, int b) => a + b;
static int Subtract(int a, int b) => a - b;
static int Multiply(int a, int b) => a * b;
static double Divide(int a, int b) => (double)a / b;