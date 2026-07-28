using System;

// Variables for data acess
string? readResult;
string menuSelection = "";
string tempCoversor = "";
string weightConversor = "";
string heightConversor = "";

// Flag
bool exitProgram = false;
bool exitSubMenu = false;

// Auxiliar methods
string errorMessage = "The caractere '{0}' is not valid";
string exitMessage = "Press the 'Enter' key to exit";


do
{
    // Display menu
    Console.Clear();
    Console.WriteLine("\tMEASURE CONVERTER");
    Console.WriteLine();
    Console.WriteLine("1. Temperature converter");
    Console.WriteLine("2. Weight converter");
    Console.WriteLine("3. Footage converter");
    Console.WriteLine("4. Exit");

    readResult = Console.ReadLine();
    if (readResult != null)
        menuSelection = readResult.ToLower();

    switch (menuSelection)
    {
        case "1":
            TempConversion();
            break;

        case "2":
            WeightConversion();
            break;

        case "3":
            FootageConversion();
            break;

        case "4":
            exitProgram = true;
            break;

    }
} while (exitProgram == false);




//  --- METHODS ---

void TempConversion() // METHOD FOR TEMP CONVERSION -------
{
    Console.Clear();
    Console.WriteLine("1. °C > °F");
    Console.WriteLine("2. °F > °C");

    readResult = Console.ReadLine();
    if (readResult != null)
        tempCoversor = readResult.ToLower();

    do
    {
        switch (tempCoversor)
        {
            case "1":
                Console.Clear();
                Console.Write("Enter your temperature: ");
                readResult = Console.ReadLine();

                if (readResult != null)
                    if (double.TryParse(readResult, out double tempCelsius) || readResult.Contains("-"))
                    {
                        double tempFahrenheit = (tempCelsius * 1.8) + 32;// Formula
                        Console.WriteLine($"{tempFahrenheit.ToString(@"F1")}°F");

                        Console.WriteLine(exitMessage);
                        Console.ReadLine();
                        exitSubMenu = true;
                    }
                    else {
                        string message = string.Format(errorMessage, readResult);
                        Console.WriteLine(message);
                        Console.ReadLine();
                    }
                break;

            case "2":
                Console.Clear();
                Console.Write("Enter you temperature: ");
                readResult = Console.ReadLine();

                if (readResult != null)
                    if (double.TryParse(readResult, out double tempFahrenheit) || readResult.Contains("-"))
                    {
                        double tempCelsius = (tempFahrenheit - 32) / 1.8; // Formula
                        Console.WriteLine($"{tempCelsius.ToString(@"F1")}°C");

                        Console.WriteLine(exitMessage);
                        Console.ReadLine();
                        exitSubMenu = true;
                    }
                    else {
                        string message = string.Format(errorMessage, readResult);
                        Console.WriteLine(message);
                        Console.ReadLine();
                    }
                break;
        }
    } while (exitSubMenu == false);
}

void WeightConversion() // METHOD FOR WEIGHT CONVERSION -------
{
    Console.Clear();
    Console.WriteLine("1. Kg > lb");
    Console.WriteLine("2. lb > Kg");

    readResult = Console.ReadLine();
    if (readResult != null)
        weightConversor = readResult.ToLower();

    do
    {
        switch (weightConversor)
        {
            case "1":
                Console.Clear();
                Console.Write("Enter your weight: ");
                readResult = Console.ReadLine();

                if (double.TryParse(readResult, out double weightKg))
                {
                    double lbResult = weightKg * 2.20462;
                    Console.WriteLine($"{lbResult.ToString(@"F2")}lb");

                    Console.WriteLine(exitMessage);
                    Console.ReadLine();
                    exitSubMenu = true;
                }
                else {
                    string message = string.Format(errorMessage, readResult);
                    Console.WriteLine(message);
                    Console.ReadLine();
                }
                break;

            case "2":
                Console.Clear();
                Console.Write("Enter your weight: ");
                readResult = Console.ReadLine();

                if (double.TryParse(readResult, out double weightLb))
                {
                    double kgResult = weightLb * 0.45359; // Formula
                    Console.WriteLine($"{kgResult.ToString(@"F2")}Kg");

                    Console.WriteLine(exitMessage);
                    Console.ReadLine();
                    exitSubMenu = true;
                }
                else {
                    string message = string.Format(errorMessage, readResult);
                    Console.WriteLine(message);
                    Console.ReadLine();
                }
                break;
        }
    } while (exitSubMenu == false);
}

void FootageConversion() // METHOD FOR FOOTAGE CONVERSION -------
{
    Console.Clear();
    Console.WriteLine("1. M > ft");
    Console.WriteLine("2. ft > M");

    readResult = Console.ReadLine();
    if (readResult != null)
        heightConversor = readResult.ToLower();

    do
    {
        switch (heightConversor)
        {
            case "1":
                Console.Clear();
                Console.Write("Enter your footage: ");
                readResult = Console.ReadLine();

                if (double.TryParse(readResult, out double heightM))
                {
                    double resultFt = heightM * 3.28; // Formula
                    Console.WriteLine($"{resultFt.ToString(@"F1")}ft");

                    Console.WriteLine(exitMessage);
                    Console.ReadLine();
                    exitSubMenu = true;
                }
                else {
                    string message = string.Format(errorMessage, readResult);
                    Console.WriteLine(message);
                    Console.ReadLine();
                }
                break;

            case "2":
                Console.Clear();
                Console.Write("Enter your height: ");
                readResult = Console.ReadLine();

                if (double.TryParse(readResult, out double heightFt))
                {
                    double resultM = heightFt * 0.304; // Formula
                    Console.WriteLine($"{resultM.ToString(@"F2")}M");

                    Console.WriteLine(exitMessage);
                    Console.ReadLine();
                    exitSubMenu = true;
                }
                else {
                    string message = string.Format(errorMessage, readResult);
                    Console.WriteLine(message);
                    Console.ReadLine();
                }
                break;
        }
    } while (exitSubMenu == false);
}