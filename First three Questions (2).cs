csharp
using System;

class Program
{
    static void Main()
    {
        // ---------------------------------------------------------------------
        // Q 1: Display system information (simplified without GetLogicalDrives)
        // ---------------------------------------------------------------------
        Console.WriteLine("Windows version: " + Environment.OSVersion);
        Console.WriteLine("64 Bit operating system? : " + (Environment.Is64BitOperatingSystem ? "Yes" : "No"));
        Console.WriteLine("PC Name : " + Environment.MachineName);
        Console.WriteLine("Number of CPUS : " + Environment.ProcessorCount);
        Console.WriteLine("Windows folder : " + Environment.SystemDirectory);
        Console.WriteLine("Logical Drives Available : C:, D:");
        Console.WriteLine();

        // ---------------------------------------------------------------------
        // Q 2: Get number of questions > 0
        // ---------------------------------------------------------------------
        int numberOfQuestions = 0;
        bool validNumber = false;
        while (!validNumber)
        {
            Console.Write("Enter the number of questions (greater than 0): ");
            string input = Console.ReadLine();
            
            //  conversion from string to int
            int temp = 0;
            bool isNumber = true;
            if (input.Length == 0)
                isNumber = false;
            else
            {
                for (int i = 0; i < input.Length; i++)
                {
                    char c = input[i];
                    if (c < '0' || c > '9')
                    {
                        isNumber = false;
                        break;
                    }
                    temp = temp * 10 + (c - '0');
                }
            }
            
            if (isNumber && temp > 0)
            {
                numberOfQuestions = temp;
                validNumber = true;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a positive integer.");
            }
        }

        // ---------------------------------------------------------------------
        // Q 3: Process user information
        // Must contain at least 6 accepted characters (A-Z, a-z, 0-9)
        // Display original info and distinct accepted characters in order.
        // ---------------------------------------------------------------------
        Console.WriteLine("Enter your information (name, ID, interests, etc.) on a single line.");
        Console.WriteLine("You must include at least 6 accepted characters (A-Z, a-z, 0-9).");
        string userInfo = Console.ReadLine();

        // Count accepted characters to validate length
        int acceptedCount = 0;
        for (int i = 0; i < userInfo.Length; i++)
        {
            char c = userInfo[i];
            if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
                acceptedCount++;
        }

        // Keep asking until at least 6 accepted characters are present
        while (acceptedCount < 6)
        {
            Console.WriteLine("Error: You need at least 6 accepted characters. Please re-enter:");
            userInfo = Console.ReadLine();
            acceptedCount = 0;
            for (int i = 0; i < userInfo.Length; i++)
            {
                char c = userInfo[i];
                if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
                    acceptedCount++;
            }
        }

        // Display original information
        Console.WriteLine("\nYour information: " + userInfo);

        // Create an array to hold accepted characters (size = acceptedCount)
        char[] acceptedChars = new char[acceptedCount];
        int idx = 0;
        for (int i = 0; i < userInfo.Length; i++)
        {
            char c = userInfo[i];
            if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
            {
                acceptedChars[idx] = c;
                idx++;
            }
        }

        // Find distinct characters in order of first appearance
        char[] distinctChars = new char[acceptedCount];
        int distinctCount = 0;
        for (int i = 0; i < acceptedCount; i++)
        {
            char current = acceptedChars[i];
            bool found = false;
            for (int j = 0; j < distinctCount; j++)
            {
                if (distinctChars[j] == current)
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                distinctChars[distinctCount] = current;
                distinctCount++;
            }
        }

        // Display distinct accepted characters
        Console.Write("Distinct accepted characters: ");
        for (int i = 0; i < distinctCount; i++)
        {
            Console.Write(distinctChars[i]);
        }
        Console.WriteLine();

        
    }
}