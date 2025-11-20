public class ParameterDemo
{
    // 1. increases the number by 10
    public void Increase(ref int number)
    {
        number += 10;
    }
    //2. assign your full name
    public void GetFullName(out string fullName)
    {
        fullName = "Darshan Pokhrel";
    }
    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach  (int num in numbers)
        {
            sum += num;
        }
        return sum;
        
    }

}