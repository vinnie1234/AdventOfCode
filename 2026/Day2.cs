
namespace AdventOfCode;

public class Day2
{
    public static void Puzzle()
    {
        var puzzleInput = "ooybrovvorvbvrvbobbybovorvyvvbbrrbboobovvvyvbvvvvvyovyoboboyoobobvovyrrybvvobvyvvobryovyvyooovyybvooyyobyorvvvvovoyvvbboyyoobrvrvobryrvooooyvroyoryvbbobbryvrbvbvvovroboyyyrbyoovrvvvyovbyvvobovbvbvrovorbrvyovovybyvvyovvbvrbbybvoovooobvyvbvoovroyvbvbrvvorbyovrbyvbyyvborrooboovyyyybyvvyovvovoorooyovvbbyyvyyvvrvbbvvbyyyryvyoyvvvvyvbvvyorrovvvyovovbyroobvryovvbbvovoobvrvvobbbroyvvooyrovyyvobbboovbovvyobvrovvbvbvbvovoborybybobvyboyryrovrovboovbvybvvbvovobvyyyovrvvboboyyvvrorbrbbrrovvyvyyroyrrvovrbvyvoooovyboovryvvoybrvvobbvobyoooobbbvrobvyyyvvvvyvvyybvoyoyovorooovovrvyvbvvvoyrooovbboyovryrvboyvvbrbvovbyyoyovvyvvyobvvyovyvvvvbvvyrovvobyvobrbvrvbyybbyvyvovyyyorvbovyyvbvoroyorbboyrobvroyovvyyrovvovorvvyvoyoovovvybobovrvvovorborvvryrbvvryyvvvrybybvoyvyovybyvyrboyyvrrbvvrovvorvrvybbbyvobbrovvvvvrvvbvrboyryryoovrovyooybyorrooorovyyvbvyobovyvovvoooyoyvvvvobvvvvvvobvyybbbyvyyyvoovvyyvbbrbybbvoyvrooobvorbooobrvvorbvbovroyvrvvbvvbvbrr";

        Part1(puzzleInput);
        Part2(puzzleInput);
    }

    private static void Part1(string puzzleInput)
    {
        var charArray = puzzleInput.ToCharArray();

        var mapCharactersToNumbers = new Dictionary<char, int>()
        {
            { 'r', 1 },
            { 'o', 2 },
            { 'y', 3 },
            { 'g', 4 },
            { 'b', 5 },
            { 'v', 6 }
        };

        var lastCharacter = 'r';
        var steps = 0;
        foreach (var c in charArray)
        {
            var lastCharacterNumber = mapCharactersToNumbers[lastCharacter];
            var currentCharacterNumber = mapCharactersToNumbers[c];

            if (currentCharacterNumber > lastCharacterNumber) steps += currentCharacterNumber - lastCharacterNumber;
            if(currentCharacterNumber < lastCharacterNumber) steps += 6 - (lastCharacterNumber - currentCharacterNumber);
            if(currentCharacterNumber == lastCharacterNumber) steps += 6;

            lastCharacter = c;
        }

        Console.WriteLine($"Day 2 - Part 1 {steps}");
    }

    private static void Part2(string puzzleInput)
    {
        var charArray = puzzleInput.ToCharArray();

        var mapCharactersToNumbers = new Dictionary<char, int>()
        {
            { 'r', 1 },
            { 'o', 2 },
            { 'y', 3 },
            { 'g', 4 },
            { 'b', 5 },
            { 'v', 6 }
        };

        var orderedCharArray = charArray
            .OrderBy(c => c == 'r' ? 0 : 7 - mapCharactersToNumbers[c])
            .ToArray();
        
        var lastCharacter = 'r';
        var steps = 0;
        foreach (var c in orderedCharArray)
        {
            var lastCharacterNumber = mapCharactersToNumbers[lastCharacter];
            var currentCharacterNumber = mapCharactersToNumbers[c];

            if (currentCharacterNumber > lastCharacterNumber) steps += currentCharacterNumber - lastCharacterNumber;
            if(currentCharacterNumber < lastCharacterNumber) steps += 6 - (lastCharacterNumber - currentCharacterNumber);
            if(currentCharacterNumber == lastCharacterNumber) steps += 6;

            lastCharacter = c;
        }

        Console.WriteLine($"Day 2 - Part 2 {steps}");
    }
}