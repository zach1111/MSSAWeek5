/*
1. Given an integer x, return true if x is a palindrome, and false otherwise.
Example 1
Input: x = 121
Output: true
Explanation: 121 reads as 121 from left to right and from right to left.
Example 2:
Input: x = -121
Output: false
Explanation: From left to right, it reads -121. From right to left, it becomes 121-. Therefore it is not a palindrome.
*/



int[] testNumbers = {2000, 2002, -121};

foreach (int number in testNumbers)
{
    Console.WriteLine($"{number} a palindrome? {CheckPalindrome(number)}");
}



bool CheckPalindrome(int number)
{
    int reversedInt = 0;
    int referenceInt = number;

    if (number < 0) return false;
    
    while (number > 0)
    {
        reversedInt = (reversedInt * 10) + (number % 10);
        number /= 10;
    }

    return reversedInt == referenceInt;
}