while (true)
{
    Console.WriteLine("\n--- Alabama State Park System ---");
    Console.WriteLine("1. Compass");
    Console.WriteLine("2. Park Fees");
    Console.WriteLine("3. Exit");
    Console.Write("Select number to begin: ");

    string userChoice = Console.ReadLine();

    if (userChoice == "1")
    {
        Compass.Run();
    }
    else if (userChoice == "2")
    {
        ParkFees.Run();
    }
    else if (userChoice == "3")
    {
        Console.WriteLine("Goodbye!");
        break;
    }
    else
    {
        Console.WriteLine("Invalid choice. Please try again.");
    }
}

class Compass
{
    public static void Run()
    {
        Console.Write("\nHow many right turns have you made? ");
        string rightInput = Console.ReadLine();
        int right = int.Parse(rightInput);

        Console.Write("How many left turns have you made? ");
        string leftInput = Console.ReadLine();
        int left = int.Parse(leftInput);

        int netTurns = (right - left) % 4;
        if (netTurns < 0) netTurns += 4;

        string direction;
        if (netTurns == 0) direction = "North";
        else if (netTurns == 1) direction = "East";
        else if (netTurns == 2) direction = "South";
        else direction = "West";

        Console.WriteLine($"\nYou are facing: {direction}");

        if (netTurns == 0)
        {
            Console.WriteLine("You are already facing North.");
        }
        else
        {
            int needLeft = (4 - netTurns) % 4;
            int needRight = netTurns;

            if (needLeft <= needRight)
            {
                Console.WriteLine($"To face North again, turn LEFT {needLeft} time(s).");
                for (int i = 1; i <= needLeft; i++)
                {
                    Console.WriteLine($" Step {i}: Turn LEFT");
                }
            }
            else
            {
                Console.WriteLine($"To face North again, turn RIGHT {needRight} time(s).");
                for (int i = 1; i <= needRight; i++)
                {
                    Console.WriteLine($" Step {i}: Turn RIGHT");
                }
            }
        }
    }
}
class ParkFees
{
    public static void Run()
    {
        const double adultTicket = 15.0;
        const double childTicket = 11.25; 
        const double rvFee = 35.0;
        const double carFee = 12.0;
        const double occupancyTax = 6.0;
        const double federalTaxRate = 0.07;

        Console.Write("\nAre you driving an RV? (yes/no): ");
        string vehicle = Console.ReadLine().ToLower();
        double vehicleFee = (vehicle == "yes") ? rvFee : carFee;

        Console.Write("How many adults? ");
        string numAdult = Console.ReadLine();
        int adults = int.Parse(numAdult);

        Console.Write("How many children? ");
        string numChildren = Console.ReadLine();
        int children = int.Parse(numChildren);

        int totalAttendees = adults + children;

        double ticketTotal = (adults * adultTicket) + (children * childTicket);
        double subTotal = vehicleFee + ticketTotal;

        if (totalAttendees >= 6)
        {
            subTotal += occupancyTax;
        }

        double costTotal = subTotal + (subTotal * federalTaxRate);

        Console.WriteLine($"\nTotal due: {costTotal:C2}");

        Console.Write("Enter amount paid: ");
        string userPaid = Console.ReadLine();
        double costPaid = double.Parse(userPaid);

        if (costPaid < costTotal)
        {
            Console.WriteLine("Error: Amount paid is less than amount owed. Pay remaining balance.");
        }
        else
        {
            Console.WriteLine($"Change due: {(costPaid - costTotal):C2}");
        }
    }
}
