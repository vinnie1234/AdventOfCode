namespace AdventOfCode;

public class Day4
{
    public static void Puzzle()
    {
        var input = File.ReadAllLines("C:\\Project\\me\\Adventofcode\\2026\\Files\\Day4\\input.txt");
        Part1(input);
        Part2(input);
    }

    private static void Part1(string[] input)
    {
        var barcodeRow = new Dictionary<int, List<string>>();
        
        for (var x = 0; x < input.Length; x++)
        for (var i = 0; i < input[x].Length; i++)
        {
            if (!barcodeRow.ContainsKey(x))
                barcodeRow[x] = [];
            
            barcodeRow[x].Add($"{input[x][i]}"); 
        }
        var totalInstructions = 0;

        foreach (var row in barcodeRow)
        {
            var length = row.Value.Count;
            var instructions = 0;
            var found = false;

            for (var i = 0; i < length; i++)
            {
                if (found) break;

                instructions = i + 1;
                var slots = new Dictionary<int, string>();     

                for (var x = 0; x < length; x++)             
                {
                    var x2 = x % instructions;                  

                    if (slots.TryGetValue(x2, out var value) && !(row.Value[x] == "?" || value == row.Value[x]))   
                        break;

                    if (row.Value[x] != "?")                    
                        slots[x2] = row.Value[x];

                    if (x == length - 1)                        
                        found = true;
                }
            }

            totalInstructions += instructions;
        }
        
        Console.WriteLine($"Day 4 - Part 1: {totalInstructions}");
    }
    
    private static void Part2(string[] input)
    {
        var result = string.Join("", input);
        var barcodeRow = new Dictionary<int, List<string>>();
        barcodeRow[0] = [];                                

        foreach (var t in result)
            barcodeRow[0].Add($"{t}");

        var totalInstructions = 0;

        foreach (var row in barcodeRow)
        {
            var length = row.Value.Count;
            var instructions = 0;
            var found = false;

            for (var i = 0; i < length; i++)
            {
                if (found) break;

                instructions = i + 1;
                var slots = new Dictionary<int, string>();     

                for (var x = 0; x < length; x++)             
                {
                    var x2 = x % instructions;                  

                    if (slots.TryGetValue(x2, out var value) && !(row.Value[x] == "?" || value == row.Value[x]))   
                        break;

                    if (row.Value[x] != "?")                    
                        slots[x2] = row.Value[x];

                    if (x == length - 1)                        
                        found = true;
                }
            }

            totalInstructions += instructions;
        }
        
        Console.WriteLine($"Day 4 - Part 1: {totalInstructions}");
    }
}