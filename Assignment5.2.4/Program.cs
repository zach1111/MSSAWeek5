/*
4. Write a program in C# Sharp to check whether a given string is Palindrome or not using recursion.
Test Data :
Input a string : RADAR
Expected Output :
The string is Palindrome.
*/

string? testString;

while (true)
{
    Console.Write("Input a string: ");
    if ((testString = Console.ReadLine()) != "")
    {
        break;
    }
}

if (CheckPalindrome(testString, 0)) Console.WriteLine($"{testString} is a Palindrome");
else Console.WriteLine($"{testString} is not a palindrome");



bool CheckPalindrome(string testString, int index)
{
    if (index >= testString.Length/2) return true;
    if (testString[index] != testString[testString.Length - 1 - index]) return false;

    return CheckPalindrome(testString, index + 1);
}