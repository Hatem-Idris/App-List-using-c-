using System.ComponentModel.DataAnnotations;

List<int> appList = [3, 4, 5, 6, 8, 10, 20, 18, 14, 12, 50, 16, 55, 90];
string Choices = string.Empty;
do
{
    Console.WriteLine("\n1- Print list");
    Console.WriteLine("2- Add new number to the list");
    Console.WriteLine("3- Display mean of the numbers");
    Console.WriteLine("4- Display smallest of the numbers");
    Console.WriteLine("5- Display largest of the numbers");
    Console.WriteLine("6- Find a number index in the list");
    Console.WriteLine("7- Clear the whole list");
    Console.WriteLine("8- How many inside the list");
    Console.WriteLine("9- Calc total value of all numbers inside the list");
    Console.WriteLine("10- Sort list acs");
    Console.WriteLine("11- Sort list dec");
    Console.WriteLine("12- Remove a number from the list");
    Console.WriteLine("13- Split list into odd & even");
    Console.WriteLine("To randomly fill the list press R");
    Console.WriteLine("To quit press Q");
    Console.WriteLine("Enter your choice: ");
    Choices = Console.ReadLine();
    Console.Clear();

    switch (Choices)
    {
        case "1":
            {
                Console.WriteLine("\n");
                if (appList.Count == 0)
                {
                    Console.WriteLine("List is empty!");
                }
                else
                {
                    Console.Write("[");
                    for (int i = 0; i < appList.Count; i++)
                    {
                        Console.Write($"{appList[i]} ");
                    }
                Console.Write("]");
                }
                Console.WriteLine("\n");
            }
            break;
        case "2":
            {
                Console.WriteLine("\n");
                Console.Write("[ ");
                for (int i = 0; i < appList.Count; i++)
                {
                    Console.Write($"{appList[i]} ");
                }
                Console.Write("] ");
                Console.WriteLine("Please enter number: ");
                int addValue = Convert.ToInt32(Console.ReadLine());
                appList.Add(addValue);
                Console.Write("[ ");
                for (int i = 0; i < appList.Count; i++)
                {
                    Console.Write($"{appList[i]} ");
                }
                Console.Write("]");
                Console.WriteLine("\n");
                Console.WriteLine("Number added to the list");
            }
            break;
        case "3":
            {
                Console.WriteLine("\n");
                if (appList.Count == 0)
                {
                    Console.WriteLine("Unable to calculate the mean - list is empty");
                }
                else
                {
                    Console.Write("[ ");
                    for (int i = 0; i < appList.Count; i++)
                    {
                        Console.Write($"{appList[i]} ");
                    }
                    Console.Write("] ");
                    double sum = 0;
                    for (int i = 0; i < appList.Count; i++)
                    {
                        sum += appList[i];
                    }

                    double mean = sum / appList.Count;
                    Console.WriteLine($"The mean is: {mean}");
                }
            }
            break;
        case "4":
            {
                Console.WriteLine("\n");
                if (appList.Count == 0)
                {
                    Console.WriteLine("Unable to determine the smallest number - list is empty");
                }
                else
                {
                    Console.Write("[ ");
                    for (int i = 0; i < appList.Count; i++)
                    {
                        Console.Write($"{appList[i]} ");
                    }
                    Console.Write("] ");
                    int minNumber = appList[0];

                    for (int i = 1; i < appList.Count; i++)
                    {
                        if (appList[i] < minNumber)
                        {
                            minNumber = appList[i];
                        }
                    }
                    Console.WriteLine($"The smallest number is: {minNumber}");
                }
            }
            break;
        case "5":
            {
                Console.WriteLine("\n");
                if (appList.Count == 0)
                {
                    Console.WriteLine("Unable to determine the largest number - list is empty");
                }
                else
                {
                    Console.Write("[ ");
                    for (int i = 0; i < appList.Count; i++)
                    {
                        Console.Write($"{appList[i]} ");
                    }
                    Console.Write("] ");
                    int largeNumber = appList[0];

                    for (int i = 1; i < appList.Count; i++)
                    {
                        if (appList[i] > largeNumber)
                        {
                            largeNumber = appList[i];
                        }
                    }
                    Console.WriteLine($"The largest number is: {largeNumber}");
                }
            }
            break;
        case "6":
            {
                Console.WriteLine("\n");
                if (appList.Count == 0)
                {
                    Console.WriteLine("The list is empty, nothing to find.");
                }
                else
                {
                    Console.Write("[ ");
                    for (int i = 0; i < appList.Count; i++)
                    {
                        Console.Write($"{appList[i]} ");
                    }
                    Console.Write("] ");
                    Console.Write("Enter the number to find: ");
                    int searchNumber = Convert.ToInt32(Console.ReadLine());

                    bool isFound = false;

                    for (int i = 0; i < appList.Count; i++)
                    {
                        if (appList[i] == searchNumber)
                        {
                            Console.WriteLine($"{searchNumber} was found at index: {i}");
                            isFound = true;
                            break;
                        }
                    }

                    if (!isFound)
                    {
                        Console.WriteLine($"{searchNumber} was not found in the list.");
                    }
                }
            }
            break;
        case "7":
            {
                Console.WriteLine("\n");
                appList.Clear();
                Console.WriteLine("The whole list has been cleared successfully.");
            }
            break;
        case "8":
            {
                Console.WriteLine("\n");
                int count = appList.Count;

                Console.WriteLine($"There are {count} numbers inside the list.");
                Console.Write("[");
                for (int i = 0; i < appList.Count; i++)
                {
                    Console.Write($"{appList[i]} ");
                }
                Console.Write("]");
                Console.WriteLine("\n");
            }
            break;
        case "9":
            {
                Console.WriteLine("\n");
                if (appList.Count == 0)
                {
                    Console.WriteLine("The list is empty");
                }
                else
                {
                    Console.Write("[ ");
                    for (int i = 0; i < appList.Count; i++)
                    {
                        Console.Write($"{appList[i]} ");
                    }
                    Console.Write("] ");

                    int total = 0;

                    for (int i = 0; i < appList.Count; i++)
                    {
                        total += appList[i];
                    }

                    Console.WriteLine($"The total value of all numbers is: {total}");
                }
            }
            break;
        case "10":
            {
                Console.WriteLine("\n");
                if (appList.Count == 0)
                {
                    Console.WriteLine("The list is empty!");
                }
                else
                {
                    for (int i = 0; i < appList.Count - 1; i++)
                    {
                        for (int j = 0; j < appList.Count - i - 1; j++)
                        {
                            if (appList[j] > appList[j + 1])
                            {
                                int temp = appList[j];
                                appList[j] = appList[j + 1];
                                appList[j + 1] = temp;
                            }
                        }
                    }
                    Console.WriteLine("List sorted ascendingly");
                    Console.Write("[");
                    for (int i = 0; i < appList.Count; i++)
                    {
                        Console.Write($"{appList[i]} ");
                    }
                    Console.Write("]");
                    Console.WriteLine("\n");
                }
            }
            break;
        case "11":
            {
                Console.WriteLine("\n");
                if (appList.Count == 0)
                {
                    Console.WriteLine("The list is empty!");
                }
                else
                {
                    for (int i = 0; i < appList.Count - 1; i++)
                    {
                        for (int j = 0; j < appList.Count - i - 1; j++)
                        {
                            if (appList[j] < appList[j + 1])
                            {
                                int temp = appList[j];
                                appList[j] = appList[j + 1];
                                appList[j + 1] = temp;
                            }
                        }
                    }
                    Console.WriteLine("List sorted descendingly");
                    Console.Write("[");
                    for (int i = 0; i < appList.Count; i++)
                    {
                        Console.Write($"{appList[i]} ");
                    }
                    Console.Write("]");
                    Console.WriteLine("\n");
                }
            }
            break;
        case "12":
            {
                Console.WriteLine("\n");
                Console.Write("[ ");
                for (int i = 0; i < appList.Count; i++)
                {
                    Console.Write($"{appList[i]} ");
                }
                Console.Write("] ");

                if (appList.Count == 0)
                {
                    Console.WriteLine("The list is empty, nothing to remove.");
                }
                else
                {
                    Console.Write("Enter the number you want to delete: ");
                    int numberToDelete = Convert.ToInt32(Console.ReadLine());

                    bool isRemoved = appList.Remove(numberToDelete);

                    if (isRemoved)
                    {
                        Console.WriteLine($"Number {numberToDelete} has been removed");
                        Console.Write("[ ");
                        for (int i = 0; i < appList.Count; i++)
                        {
                            Console.Write($"{appList[i]} ");
                        }
                        Console.Write("] ");
                    }
                    else
                    {
                        Console.WriteLine($"Number {numberToDelete} is not in the list.");
                    }
                }
            }
            break;
        case "13":
            {
                if (appList.Count == 0)
                {
                    Console.WriteLine("The list is empty!");
                }
                else
                {
                    List<int> evenList = new List<int>();
                    List<int> oddList = new List<int>();

                    for (int i = 0; i < appList.Count; i++)
                    {
                        if (appList[i] % 2 == 0)
                        {
                            evenList.Add(appList[i]);
                        }
                        else
                        {
                            oddList.Add(appList[i]);
                        }
                    }

                    Console.Write("Even Numbers: [ ");
                    for (int i = 0; i < evenList.Count; i++)
                    {
                        Console.Write($"{evenList[i]} ");
                    }
                    Console.WriteLine("]");
                    Console.WriteLine("\n");
                    Console.Write("Odd Numbers: [ ");
                    for (int i = 0; i < oddList.Count; i++)
                    {
                        Console.Write($"{oddList[i]} ");
                    }
                    Console.WriteLine("]");
                }
            }
            break;

            //------------- AI لتسريع البروسيس بدل إضافة الارقام يدوي بعد المسح إستخدمت---------------
        case "R":
        case "r":
            {
                Console.Write("How many random numbers do you want to add? ");

                if (int.TryParse(Console.ReadLine(), out int count))
                {
                    Random rand = new Random();

                    for (int i = 0; i < count; i++)
                    {
                        int randomNumber = rand.Next(1, 101);
                        appList.Add(randomNumber);
                    }

                    Console.WriteLine($"Successfully added {count} random numbers to the list.");
                    Console.Write("[");
                    for (int i = 0; i < appList.Count; i++)
                    {
                        Console.Write($"{appList[i]} ");
                    }
                    Console.Write("]");
                    Console.WriteLine("\n");
                }
                else
                {
                    Console.WriteLine("Invalid input! Please enter a valid number.");
                }
            }
            break;
        //------------- AI لتسريع البروسيس بدل إضافة الارقام يدوي بعد المسح إستخدمت---------------
        case "q":
        case "Q":
            {
                Console.WriteLine("Goodbye!");
            }
            break;
        default:
            {
                Console.WriteLine("Invalid choice");
            }
            break;
    }
} while (Choices.ToUpper() != "Q");