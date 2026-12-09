/*
3. Write a program in C# Sharp to print numbers from n to 1 using recursion.
Test Data :
How many numbers to print : 10
Expected Output :
10 9 8 7 6 5 4 3 2 1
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
    Console.Write(count + " ");
    PrintNaturals(count - 1);
}