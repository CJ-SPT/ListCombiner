using System.Text.Json;

namespace ListCombiner;

public static class Program
{
    public static void Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.WriteLine("Usage: ListCombiner.exe <input file> <input file2>");
            return;
        }

        if (!File.Exists(args[0]))
        {
            Console.WriteLine($"File {args[0]} does not exist");
            return;
        }

        if (!File.Exists(args[1]))
        {
            Console.WriteLine($"File {args[1]} does not exist");
            return;
        }
        
        var file1Text = File.ReadAllText(args[0]);
        var file2Text = File.ReadAllText(args[1]);

        var list1Json = JsonSerializer.Deserialize<List<string>>(file1Text)!;
        var list2Json = JsonSerializer.Deserialize<List<string>>(file2Text)!;
        
        var combined = list1Json.Union(list2Json);
        
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        
        var outPath = Path.Combine(Directory.GetCurrentDirectory(), "output.json");
        File.WriteAllText(outPath, JsonSerializer.Serialize(combined, options));
        
        Console.WriteLine($"Done: Written to: {outPath}");
        Console.ReadLine();
    }
}