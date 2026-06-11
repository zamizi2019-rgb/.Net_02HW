Console.WriteLine("Task 1");
int.TryParse(Console.ReadLine(), out int age);
if (1 <= age && age <= 100)
{
    if (age%3 == 0 && age%5 == 0)
    {
        Console.WriteLine("Fizz Buzz");
    }
    else if (age%3 == 0) 
    {
        Console.WriteLine("Fizz"); 
    }
    else if (age%5 == 0) 
    {
        Console.WriteLine("Buzz"); 
    }
    
}
else
{
    Console.WriteLine("Error");
}

Console.WriteLine("Task 2");
int.TryParse(Console.ReadLine(), out int first);
int.TryParse(Console.ReadLine(), out int second);
double result_2 = (double)first*second / 100;
Console.WriteLine($"{result_2}");

Console.WriteLine("Task 3");
int number = 0;
int result_3 = 0;
while (number < 4)
{
    int.TryParse(Console.ReadLine(), out int digit);
    if (0 <= digit && digit <= 9)
    {
        if (number == 0 && digit == 0)
        { 
            Console.WriteLine("First digit cannot be 0");
            
        }
        else
        {
            result_3 = result_3 * 10 + digit;
            number++;
        }
    }
    else
    {
        Console.WriteLine("Error");
    }
}
Console.WriteLine($"{result_3}");

Console.WriteLine("Task 4");
Console.WriteLine("Enter 6-digit number:");
int.TryParse(Console.ReadLine(), out int SixDigitNumber);
if (100000 <= SixDigitNumber && SixDigitNumber <= 999999)
{
    Console.WriteLine("Enter first index (1-6):");
    int.TryParse(Console.ReadLine(), out int first_index);
    if (first_index < 1 || first_index > 6)
    {
        Console.WriteLine("Error");
        return;
    }
    Console.WriteLine("Enter second index (1-6):");
    int.TryParse(Console.ReadLine(), out int second_index);
    if (second_index < 1 || second_index > 6)
    {
        Console.WriteLine("Error");
        return;
    }
    int TenToThePowerOfFirstIndex = 1;
    int TenToThePowerOfSecondIndex = 1;
    for (int i = 0; i < 6-first_index; i++)//это сделал для того чтобы уже найти число , проценто разделив 6-значное на которое, мы получим числа которые меняем местами
    {
        TenToThePowerOfFirstIndex = TenToThePowerOfFirstIndex * 10;
    }
    for (int i = 0; i < 6-second_index; i++)
    {
        TenToThePowerOfSecondIndex = TenToThePowerOfSecondIndex * 10;
    }
    int first_number=(SixDigitNumber / TenToThePowerOfFirstIndex)%10;
    int second_number=(SixDigitNumber / TenToThePowerOfSecondIndex)%10;

    SixDigitNumber=SixDigitNumber-first_number*TenToThePowerOfFirstIndex-second_number*TenToThePowerOfSecondIndex;

    SixDigitNumber=SixDigitNumber+first_number*TenToThePowerOfSecondIndex+second_number*TenToThePowerOfFirstIndex;

    Console.WriteLine($"{SixDigitNumber}");
}
else
{
    Console.WriteLine("Error");
}

Console.WriteLine("Task 5");
Console.WriteLine("1 - Fahrenheit to Celsius");
Console.WriteLine("2 - Celsius to Fahrenheit");
int.TryParse(Console.ReadLine(), out int choice);
if (!(choice == 1 || choice==2))
{
    Console.WriteLine("Error");
    return;
}
Console.WriteLine("Enter temperature:");
double.TryParse(Console.ReadLine(), out double temperature);
if (choice == 1)
{
    double celsius = (temperature - 32) * 5 / 9;
    Console.WriteLine($"Temperature in Celsius: {celsius}");
}
else if (choice == 2)
{
    double fahrenheit = (temperature * 9 / 5) + 32;
    Console.WriteLine($"Temperature in Fahrenheit: {fahrenheit}");
}

Console.WriteLine("Task 6");
int.TryParse(Console.ReadLine(), out int begin);
int.TryParse(Console.ReadLine(), out int end);
if (begin > end)
{
    int temp = begin;
    begin = end;
    end = temp;
}
for (int i = begin; i <= end; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine(i);
    }
}