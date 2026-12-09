/*
5.4.1
Write a program in C# Sharp to display the individual digits of a given number using recursion.
Test Data :
Input any number : 1234
Expected Output :
The digits in the number 1234 are : 1 2 3 4
*/
int numberToPrint;
Console.Write("Give number to print: ");
while (!int.TryParse(Console.ReadLine(), out numberToPrint));


Console.Write($"The digits in {numberToPrint} are: ");
PrintDigits(numberToPrint);


void PrintDigits(int inputNumber)
{
    if (inputNumber <= 0) return;
    PrintDigits(inputNumber / 10);
    Console.Write($"{inputNumber % 10} ");
}