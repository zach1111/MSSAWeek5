/*
5.4.2
Write a C# Sharp program to find the sum of the right diagonals of a matrix.
Test Data :
Input the size of the square matrix : 2
Input elements in the first matrix :
element - [0],[0] : 1
element - [0],[1] : 2
element - [1],[0] : 3
element - [1],[1] : 4
Expected Output :
The matrix is :
1 2
3 4
Addition of the right Diagonal elements is :5
*/

int squareSize;
Console.Write("Input size of square matrix: ");

while (!int.TryParse(Console.ReadLine(), out squareSize));

int[,] matrix = new int[squareSize, squareSize];
for (int row = 0; row < squareSize; row++)
{
    for (int column = 0; column < squareSize; column++)
    {
        Console.Write($"Element - [{row}],[{column}]: ");
        while (!int.TryParse(Console.ReadLine(), out matrix[row,column]));
    }
}

Console.WriteLine("The matrix is:");
for (int row = 0; row < squareSize; row++)
{
    for (int column = 0; column < squareSize; column++)
    {
        Console.Write($"{matrix[row,column]} ");
    }
    Console.WriteLine();
}

Console.WriteLine($"The right diagonal sums to: {SumRDiagonal(matrix)}");


int SumRDiagonal(int[,] matrix)
{
    int sum = 0;
    int squareSize = matrix.GetLength(0);
    for (int i = 0; i < squareSize; i ++)
    {
        sum += matrix[i, matrix.GetLength(0) - 1 - i];
    }
    return sum;
}