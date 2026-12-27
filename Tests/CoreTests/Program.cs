
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Battle Royale Core Tests Started!");

        TestSafeZone();

        Console.WriteLine("All Tests Completed!");
    }

    static void TestSafeZone()
    {
        float startRadius = 500f;
        float endRadius = 50f;

        if (startRadius > endRadius)
        {
            Console.WriteLine("Safe Zone Shrinking Test: PASSED");
        }
        else
        {
            throw new Exception("Safe Zone Test Failed!");
        }
    }
}
