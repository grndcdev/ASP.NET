using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        //StringConversion();
        //EscapeString();
        //StringAsArray();
        //StringAppend();
        //InterpolationAndLiteral();
        //StringBuilderDemo();
        //WorkingWithArrays();
        //PadAndTrim();
        GettingATestString();

    }
    private static void StringConversion()
    {
        string testString = "tHis iS tHe FBI Calling!";
        TextInfo currentTextInfo = CultureInfo.CurrentCulture.TextInfo;

        string result;

        result = testString.ToLower();

        Console.WriteLine(result);

        result = testString.ToUpper();
        Console.WriteLine(result);

        result = currentTextInfo.ToTitleCase(testString);
        Console.WriteLine(result);

    }

    private static void EscapeString()
    {
        string testString = @"I am a ""boy""";

        Console.WriteLine(testString);

    }

    private static void StringAsArray()
    {
        string testString = "I am a boy";
        for (int i = 0; i < testString.Length; i++)
        {
            Console.WriteLine(testString[i]);
        }
    }

    private static void StringAppend()
    {
        string firstName = "Lethabo";
        string lastName = "Mokgadi";

        string result = "My name is " + firstName + " and my last Name is " + lastName;

        Console.WriteLine(result);

        result = string.Format("{0}, My name is {0}, {1}", firstName, lastName);
        Console.WriteLine(result);

        Console.WriteLine($"My name is {firstName} and my last name is {lastName}");

    }

    private static void InterpolationAndLiteral()
    {
        string testString = "Tim Corey";
        string result = @$"C:\Use\{testString}\ItsHim";

        Console.WriteLine(result);
    }

    private static void StringBuilderDemo()
    {

        Stopwatch builderrStopwatch = new Stopwatch();
        builderrStopwatch.Start();

        StringBuilder sb = new();

        for (int i = 0; i < 1000000; i++)
        {
            sb.Append(i);
        }

        builderrStopwatch.Stop();
        Console.WriteLine($"Time taken (String Builder): {builderrStopwatch.ElapsedMilliseconds} ms");

        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();

        string test = "";

        for (int i = 0; i < 10000; i++)
        {
            test += i;
        }

        stopwatch.Stop();
        Console.WriteLine($"Time taken (Regular String): {stopwatch.ElapsedMilliseconds} ms");
    }

    private static void WorkingWithArrays()
    {
        int[] ages = new int[] { 12, 23, 34, 45, 56, 67, 78, 89 };

        string result = String.Join(',', ages);

        Console.WriteLine(result);

        Console.WriteLine();

        string namesOfPeople = "Lethabo,Thabo,Mpho,Neo,Tumi,Kgomotso";

        string[] names = namesOfPeople.Split(',');

        Array.ForEach(names, name => Console.WriteLine(name));

    }

    private static void PadAndTrim() 
    {
        string testString = "    Lethabo    ";

        Console.WriteLine(testString.Trim());


    }

    private static void GettingATestString() 
    {
        string testString = "I am the one guy here";
        string result;

        result = testString.Substring(0);
        Console.WriteLine(result);

    }
}


       
