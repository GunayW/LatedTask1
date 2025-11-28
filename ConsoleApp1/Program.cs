public class Methods
{
  
    public bool IsEven(int number)
    {
        return number % 2 == 0;
    }


    public double FahrenheitToCelsius(double fahrenheit)
    {
        return (fahrenheit - 32) * 5.0 / 9.0;
    }


    public int[] GetDivisors(int number)
    {
        List<int> divisors = new List<int>();

        for (int i = 1; i <= number; i++)
        {
            if (number % i == 0)
                divisors.Add(i);
        }

        return divisors.ToArray();
    }
    public long Factorial(int n)
    {
        long result = 1;

        for (int i = 2; i <= n; i++)
            result *= i;

        return result;
    }

  
    public bool IsPrime(int number)
    {
        if (number <= 1) return false;

        for (int i = 2; i * i <= number; i++)
        {
            if (number % i == 0)
                return false;
        }

        return true;
    }
    public void PrintAverage(int[] arr)
    {
        double sum = 0;

        foreach (var num in arr)
            sum += num;

        double average = sum / arr.Length;
        Console.WriteLine("Ədədi orta: " + average);
    }

   
    public void PrintPrimeNumbers(int[] arr)
    {
        foreach (var num in arr)
        {
            if (IsPrime(num))
                Console.WriteLine(num);
        }
    }

 
    public double Calculator(double number1, double number2, char op)
    {
        switch (op)
        {
            case '+': return number1 + number2;
            case '-': return number1 - number2;
            case '*': return number1 * number2;
            case '/': return number2 != 0 ? number1 / number2 : double.NaN;
            default: throw new Exception("Düzgün operator daxil edilməyib!");
        }
    }
}