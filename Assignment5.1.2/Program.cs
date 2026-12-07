/*
2. Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.
Test Data :
Enter a number: 1234
Expected Output :
The sum of the digits of the number 1234 is : 10
*/


while (true)
{
    Console.Write("Enter a number (any non number to exit program): ");
    if (!int.TryParse(Console.ReadLine(), out int number)) return;
    Console.WriteLine($"Sum of digits from {number} is: {SumDigits(number)}");
}


int SumDigits(int number)
{
    int sum = 0;
    while (number > 0)
    {
        sum += number%10;
        number /= 10;
    }    
    return sum;
}