/*
1. Given a string s consisting of words and spaces, return the length of the last word in the string. A word is a maximal substring consisting of non-space characters only.
Example 1:
Input: s = "Hello World"
Output: 5
Explanation: The last word is "World" with length 5.
Example 2:
Input: s = " fly me to the moon "
Output: 4
Explanation: The last word is "moon" with length 4.
*/



string[] testCases =  ["Hello World", " fly me to the moon "];

foreach (string s in testCases)
{
    Console.WriteLine($"Input = {s}");
    Console.WriteLine($"The final word is \"{LastWord(s).Word}\" with length {LastWord(s).Length}");
}


(string Word, int Length) LastWord(string inputString)
{
    string[] words = inputString.Split(" ", StringSplitOptions.RemoveEmptyEntries);
    if (words.Length == 0)
        return ("", 0);
    return (words[^1], words[^1].Length);
}

