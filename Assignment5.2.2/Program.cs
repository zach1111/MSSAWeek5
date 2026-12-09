/*
2. Write a program in C# Sharp to print the first n natural number using recursion.
Test Data :
How many numbers to print : 10
Expected Output :
1 2 3 4 5 6 7 8 9 10
*/

int count;
while (true)
{
    Console.Write("How many numbers to print? ");
    if (int.TryParse(Console.ReadLine(), out count)) break;
}

PrintNaturals(count);


void PrintNaturals(int count)
{
    if (count <= 0) return;
    PrintNaturals(count - 1);
    Console.Write(count + " ");
}