using System;

public class InputHandler
{
    public Matrix inputMatrix()
    {
        int rows = ReadPositiveInt("Enter number of rows : ");
        int cols = ReadPositiveInt("Enter number of columns : ");

        Matrix matrix = new Matrix(rows, cols);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                double value = ReadDouble($"Enter value [{i},{j}]: ");
                matrix.setValue(i, j, value);
            }
        }

        return matrix;
    }

    public Vector inputVector()
    {
        int size = ReadPositiveInt("Enter vector size: ");
        Vector vector = new Vector(size);

        for (int i = 0; i < size; i++)
        {
            double value = ReadDouble($"Enter value [{i}]: ");
            vector.setValue(i, value);
        }

        return vector;
    }

    private int ReadPositiveInt(string prompt)
    {
        int result;
        Console.Write(prompt);
        while (!int.TryParse(Console.ReadLine(), out result) || result <= 0)
        {
            Console.Write("Invalid input. " + prompt);
        }
        return result;
    }

    private double ReadDouble(string prompt)
    {
        double result;
        Console.Write(prompt);
        while (!double.TryParse(Console.ReadLine(), out result))
        {
            Console.Write("Invalid input. " + prompt);
        }
        return result;
    }
}
