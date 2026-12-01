using System.Globalization;
using System.Xml.XPath;

internal class Program
{
    private static void Main(string[] args)
    {
        Dictionary<string, int> count;

        //count = CountWords("The quick brown fow jumps over the lazy dog. The fox!");
        //count = CountWords(" ");
        //count = CountWords("");
        //count = CountWords(null);
        //CountWords("Hello, hello HELLO! hello?");
        count = CountWords("a,b,c;d:e");

        foreach (var kv in count) 
        {
            Console.WriteLine($"Key: {kv.Key} -- Count: {kv.Value}");
            
        }

        //CountWordslinq("The quick brown fow jumps over the lazy dog. The fox!");
    }

    // No LINQ used, only loops.
    private static Dictionary<string, int>? CountWords(String input) 
    {
        var results = new Dictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);

        char[] seprators = {',','.', '?', ';', '!',' ', ':'};

        if (String.IsNullOrWhiteSpace(input)) 
        {
            return results;
        }

        var words = input.Split(seprators, StringSplitOptions.RemoveEmptyEntries);

        foreach (var w in words) 
        {
            if (results.TryGetValue(w, out int count))
            {
                results[w] = count + 1;
            }
            else 
            {
                results.Add(w, 1);
            }
        }
        return results;

    }

    //// Linq Required.
    //private static Dictionary<string, int> CountWordslinq(String input)
    //{


    //}
}