using System;
namespace Дз1
{
    internal class Program
    {
        static void Main(string[] args)
        {
int[,] testMatrix =
{
    { 2, 4, 1 },
    { 3, 5, 2 },
    { 1, 2, 4 },
};

MatrixArray matrix = new MatrixArray(testMatrix);

Console.WriteLine("Initial matrix:");
matrix.PrintMatrix();
Console.WriteLine("\n\n");

Console.WriteLine($"Average value of all array elements: {matrix.Average:F5}");
Console.WriteLine("\n\n");

int columnsCount = testMatrix.GetLength(1);
for (int col = 0; col < columnsCount; col++)
{
    Console.WriteLine($"Product of elements in column with index {col}: {matrix[col]}");
}
        }
    }
}
