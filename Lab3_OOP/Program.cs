using System;

class Program
{
    static void Main(string[] args)
    {
        InputHandler inputHandler = new InputHandler();
        MatrixCalculator matrixCalculator = new MatrixCalculator();
        VectorCalculator vectorCalculator = new VectorCalculator();

        Console.WriteLine("=== Matrix A ===");
        Matrix A = inputHandler.inputMatrix();

        Console.WriteLine("=== Matrix B ===");
        Matrix B = inputHandler.inputMatrix();

        Matrix resultMatrix = matrixCalculator.add(A, B);

        Console.WriteLine("Matrix Addition Result:");
        resultMatrix.display();

        Console.WriteLine("\n=== Vector A ===");
        Vector v1 = inputHandler.inputVector();

        Console.WriteLine("=== Vector B ===");
        Vector v2 = inputHandler.inputVector();

        Vector resultVector = vectorCalculator.add(v1, v2);

        Console.WriteLine("Vector Addition Result:");
        resultVector.display();
    }
}