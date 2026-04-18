using System.Diagnostics;

class FizzBuzz
{
    static void Main(string[] agrs)
    {
        OneReturnsOne();
        TwoReturnsTwo();
        ThreeReturnsFizz();
        FourReturnsFour();
        FiveReturnsBuzz();
        NineReturnsFizz();
        TenReturnsBuzz();
        FifteenReturnsFizzBuzz();
        ThirtyReturnsFizzBuzz();
        SixtyReturnsFizzBuzz();

        Console.WriteLine("Finish!");
    }

    public string TransformToFizzBuzz(int i)
    {
        if(i % 15 == 0)
        {
            return "FizzBuzz";
        }
        if (i % 3 == 0)
        {
            return "Fizz";
        }
        if (i % 5 == 0)
        {
            return "Buzz";
        }

        return Convert.ToString(i);
    }

    static void OneReturnsOne()
    {
        FizzBuzz fizzBuzz = new();

        string answer = fizzBuzz.TransformToFizzBuzz(1);

        Debug.Assert(answer.Equals("1"));
    }
    static void TwoReturnsTwo()
    {
        FizzBuzz fizzBuzz = new();

        string answer = fizzBuzz.TransformToFizzBuzz(2);

        Debug.Assert(answer.Equals("2"));
    }
    static void ThreeReturnsFizz()
    {
        FizzBuzz fizzBuzz = new();

        string answer = fizzBuzz.TransformToFizzBuzz(3);

        Debug.Assert(answer.Equals("Fizz"));
    }
    static void FourReturnsFour()
    {
        FizzBuzz fizzBuzz = new();

        string answer = fizzBuzz.TransformToFizzBuzz(4);

        Debug.Assert(answer.Equals("4"));
    }
    static void FiveReturnsBuzz()
    {
        FizzBuzz fizzBuzz = new();

        string answer = fizzBuzz.TransformToFizzBuzz(5);

        Debug.Assert(answer.Equals("Buzz"));
    }
    static void NineReturnsFizz()
    {
        FizzBuzz fizzBuzz = new();

        string answer = fizzBuzz.TransformToFizzBuzz(9);

        Debug.Assert(answer.Equals("Fizz"));
    }
    static void TenReturnsBuzz()
    {
        FizzBuzz fizzBuzz = new();

        string answer = fizzBuzz.TransformToFizzBuzz(10);

        Debug.Assert(answer.Equals("Buzz"));
    }
    static void FifteenReturnsFizzBuzz()
    {
        FizzBuzz fizzBuzz = new();

        string answer = fizzBuzz.TransformToFizzBuzz(15);

        Debug.Assert(answer.Equals("FizzBuzz"));
    }
    static void ThirtyReturnsFizzBuzz()
    {
        FizzBuzz fizzBuzz = new();

        string answer = fizzBuzz.TransformToFizzBuzz(30);

        Debug.Assert(answer.Equals("FizzBuzz"));
    }
    static void SixtyReturnsFizzBuzz()
    {
        FizzBuzz fizzBuzz = new();

        string answer = fizzBuzz.TransformToFizzBuzz(60);

        Debug.Assert(answer.Equals("FizzBuzz"));
    }


}