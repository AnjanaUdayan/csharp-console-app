using System;

// This class is used to perform a simple calculation task
class ValueProcessor
{
    // This method accepts two integers as input
    // It modifies the first value and prints the second value
    public void CalculateAndDisplay(int inputOne, int inputTwo)
    {
        // Perform a math operation on the first value (divide by 2)
        int processedValue = inputOne / 2;

        // Display the result of the calculation
        Console.WriteLine("First value after division by 2: " + processedValue);

        // Display the second value as it is
        Console.WriteLine("Second value provided: " + inputTwo);
    }
}

// Main class where the program starts running
class Program
{
    // Entry point of the console application
    static void Main(string[] args)
    {
        // Create an object of ValueProcessor class
        ValueProcessor processor = new ValueProcessor();

        // Call the method using normal parameters
        processor.CalculateAndDisplay(20, 45);

        // Call the method using named parameters
        processor.CalculateAndDisplay(inputOne: 30, inputTwo: 60);

        // Keep the console window open
        Console.ReadLine();
    }
}