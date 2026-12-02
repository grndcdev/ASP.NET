using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Net.Http.Headers;
using System.Runtime.Intrinsics.X86;
using System.Xml.XPath;

internal class Program
{
    private static void Main(string[] args)
    {
        Dictionary<string, int> count;

        //count = CountWords("The quick brown fox jumps over the lazy dog. The fox!");
        //count = CountWords(" ");
        //count = CountWords("");
        //count = CountWords(null);
        //count = CountWords("Hello, hello HELLO! hello?");
        //count = CountWords("a,b,c;d:e");

        count = CountWordslinq("The quick brown fow jumps over the lazy dog. The fox!");
        //count = CountWordslinq(" ");
        //count = CountWordslinq("");
        //count = CountWordslinq(null);
        //count = CountWordslinq("Hello, hello HELLO! hello?");
        //count = CountWordslinq("a,b,c;d:e");

        foreach (var kv in count)
        {
            Console.WriteLine($"The Word is: {kv.Key} \nNumber: {kv.Value}");
        }
    }

    // No LINQ used, only loops.
    private static Dictionary<string, int>? CountWords(string input) 
    {
        var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        char[] separator = {' ', ',',':',';','?','!'};

        if (String.IsNullOrEmpty(input)) { return result; }

        var words = input.Split(separator, StringSplitOptions.RemoveEmptyEntries);

        foreach (var w in words) 
        {
            if (result.TryGetValue(w, out int count))
            {
                result[w] = count + 1;
            }
            else 
            {
                result.Add(w, 1);
            }
        }

        return result;

    }

    // Linq Required.
    private static Dictionary<string, int> CountWordslinq(string input)
    {
        char[] separator = { ' ', ',', ':', ';', '?', '!' };

        var words = input.Split(separator, StringSplitOptions.RemoveEmptyEntries);

        if (String.IsNullOrWhiteSpace(input))
        {
            return new Dictionary<string, int>();
        }

        return words
            .Select(w => w)
            .GroupBy(w => w, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count());
    }
}