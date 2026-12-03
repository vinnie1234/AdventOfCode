namespace AdventOfCode;

public class Day3
{
    public static void Puzzle()
    {
        var input = File.ReadAllLines("C:\\Project\\me\\Adventofcode\\2026\\Files\\Day3\\input.txt");
        Part1(input);
        Part2(input);
    }

    public static void Part1(string[] input)
    {
        var squares = 0;
        var positionTree = new Dictionary<int, List<int>>();
        for (var x = 0; x < input.Length; x++)
        for (var i = 0; i < input[x].Length; i++)
            if (input[x][i] == '#')
            {
                if (!positionTree.ContainsKey(x))
                    positionTree[x] = [];
                
                positionTree[x].Add(i);
            }

        foreach (var treeListValue in positionTree)
        {
            var treeList = treeListValue.Value;
            for (int i = 0; i < treeList.Count; i++)
            {
                if (i == treeList.Count) return;

                var treeNumber = treeList[i];
                var otherRowsWithSameTreeNumber = positionTree
                    .Where(row => row.Key > treeListValue.Key && row.Value.Contains(treeNumber)).ToList();

                var remainingTreesRightsOfTree = treeList.Count - (i + 1);

                for (var i2 = treeList.Count - remainingTreesRightsOfTree; i2 < treeList.Count; i2++)
                {
                    var treeNumberRight = treeList[i2];
                    var size = treeNumberRight - treeNumber;
                    var bottomRow = treeListValue.Key + size;

                    if (otherRowsWithSameTreeNumber.Any(x => x.Key == bottomRow))
                        if(otherRowsWithSameTreeNumber.FirstOrDefault(x => x.Key == bottomRow).Value.Contains(treeNumberRight))
                            squares++;
                }
            }
        }
        
        Console.WriteLine($"Day 3 - Part 1: {squares}");
    }
    
    public static void Part2(string[] input)
    {
        var squares = 0;
        var positionTree = new Dictionary<int, List<int>>();
        for (var x = 0; x < input.Length; x++)
        for (var i = 0; i < input[x].Length; i++)
            if (input[x][i] == '#')
            {
                if (!positionTree.ContainsKey(x))
                    positionTree[x] = [];
                
                positionTree[x].Add(i);
            }
        
        foreach (var treeListValue in positionTree)
        {
            var treeList = treeListValue.Value;
            for (int i = 0; i < treeList.Count; i++)
            {
                if (i == treeList.Count) return;
                
                var treeNumber = treeList[i];
                var otherRowsSameOrLower = positionTree
                    .Where(row => row.Key >= treeListValue.Key).ToList();

                foreach (var otherRow in otherRowsSameOrLower)
                {
                    var otherTreeList = otherRow.Value;
                    for (var i2 = 0; i2 < otherTreeList.Count; i2++)
                    {
                        var treeNumberRight = otherTreeList[i2];
                        if (treeNumberRight <= treeNumber) continue;

                        var size = treeNumberRight - treeNumber;
                        var down = otherRow.Key - treeListValue.Key;
                        var bottomRow = treeListValue.Key + size;
                        var bottomRowRight = otherRow.Key + size;
                        if (positionTree.ContainsKey(bottomRow) && positionTree.TryGetValue(bottomRowRight, out var value))
                            if (positionTree[bottomRow].Contains(treeNumber - down)
                                && value.Contains(treeNumberRight - down))
                                squares++;
                    }
                }
            }
        }

        Console.WriteLine($"Day 3 - Part 2: {squares}");
    }
}