/*
3. Given an integer array nums, return true if any value appears at least twice in the array, and return false if every element is distinct.
Example 1:
Input: nums = [1,2,3,1]
Output: true
Example 2:
Input: nums = [1,2,3,4]
Output: false
Example 3:
Input: nums = [1,1,1,3,3,4,3,2,4,2]
Output: true
*/


int[][] testCases = 
[
    [1,2,3,1], 
    [1,2,3,4], 
    [1,1,1,3,3,4,3,2,4,2]
];

foreach (int[] numbers in testCases)
{
    Console.WriteLine($"Does array {string.Join(", ", numbers)} have any repeats?\n{HasRepeats(numbers)}");
}

bool HasRepeats(int[] numbers) =>
    numbers.Distinct().Count() != numbers.Length; //if lengths are not equal then we do have repeats