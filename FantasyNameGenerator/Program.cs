using System.Diagnostics;

namespace FantasyNameGenerator;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("=== Fantasy Name Generator ===");
        Console.WriteLine("Press Right Arrow or Spacebar to randomly generate the next letter");
        Console.WriteLine("Press Left Arrow or Backspace to delete the last letter");
        Console.WriteLine("Press a letter from A to Z to, if valid according to the generation rules, add it as the next letter");
        Console.WriteLine("Press Enter to finish the name and start another");
        Console.WriteLine("Press Escape to quit");
        Console.WriteLine();
        Console.WriteLine("Names get awkward when made too long, keep them at reasonable sizes for good results");
        Console.WriteLine("Some letter combinations may not be suited for the end of the name, needing more letters after them");
        Console.WriteLine();

        var name = string.Empty;

        while (true)
        {
            var keyInfo = Console.ReadKey(intercept: true);
            if (keyInfo.Key is ConsoleKey.RightArrow or ConsoleKey.Spacebar)
            {
                var nextLetter = ValidNextLettersDeterminer.Determine(name).GetRandom()
                    ?? throw new UnreachableException("A letter should have been generated, every letter up to now was valid.");
                name += nextLetter;
                Console.Write(name.Length == 1 ? char.ToUpper(nextLetter) : nextLetter);
            }
            else if (keyInfo.Key is ConsoleKey.LeftArrow or ConsoleKey.Backspace)
            {
                if (name.Length > 0)
                {
                    name = name[..^1];
                    Console.Write("\b \b");
                }
            }
            else if (keyInfo.Key is >= ConsoleKey.A and <= ConsoleKey.Z)
            {
                var nextLetter = char.ToLower(keyInfo.KeyChar);
                if (ValidNextLettersDeterminer.Determine(name).Contains(nextLetter))
                {
                    name += nextLetter;
                    Console.Write(name.Length == 1 ? char.ToUpper(nextLetter) : nextLetter);
                }
            }
            else if (keyInfo.Key is ConsoleKey.Enter)
            {
                Console.WriteLine();
                name = string.Empty;
            }
            else if (keyInfo.Key is ConsoleKey.Escape)
            {
                break;
            }
        }
    }
}
