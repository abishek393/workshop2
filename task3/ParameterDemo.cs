namespace task3;

class ParameterDemo
{
    public void Increase(ref int number)
    {
        number += 10;
    }
    public string GetFullName(out string fullName)
    {
        fullName = "abishek thapa";
        return fullName;
    }
    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return sum;
    }
}