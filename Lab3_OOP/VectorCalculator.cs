using System;

public class VectorCalculator
{
    private DimensionValidator validator;

    public VectorCalculator()
    {
        validator = new DimensionValidator();
    }

    public Vector add(Vector A, Vector B)
    {
        if (!validator.validateVectorAddition(A, B))
        {
            throw new System.Exception("Vector sizes do not match!");
        }

        Vector result = new Vector(A.getSize());

        for (int i = 0; i < A.getSize(); i++)
        {
            double sum = A.getValue(i) + B.getValue(i);
            result.setValue(i, sum);
        }

        return result;
    }
}
