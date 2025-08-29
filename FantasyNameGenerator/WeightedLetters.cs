using System.Diagnostics;

namespace FantasyNameGenerator;

internal class WeightedLetters
{
    private int totalWeight = 0;
    private readonly Dictionary<char, int> weightByLetter = [];

    public WeightedLetters(string primaryLetters)
    {
        IncreaseWeight(primaryLetters);
    }

    public void AddWithLowerWeight(string letters)
    {
        var alreadyExistingLetters = letters
            .Where(weightByLetter.ContainsKey)
            .ToList();
        if (alreadyExistingLetters.Count > 0)
        {
            throw new ArgumentException($"The following letters have already been added: {string.Join(", ", alreadyExistingLetters)}.");
        }

        DoubleWeights();
        IncreaseWeight(letters);
    }

    private void DoubleWeights()
    {
        foreach (var key in weightByLetter.Keys)
        {
            weightByLetter[key] *= 2;
        }

        totalWeight *= 2;
    }

    public void IncreaseWeight(string letters, int amount = 1)
    {
        foreach (var letter in letters)
        {
            weightByLetter.TryGetValue(letter, out var currentQuantity);
            weightByLetter[letter] = currentQuantity + amount;
            totalWeight += amount;
        }
    }

    public void IncreaseWeightWhenExisting(string letters, int amount = 1)
    {
        foreach (var letter in letters)
        {
            if (weightByLetter.TryGetValue(letter, out var currentQuantity))
            {
                weightByLetter[letter] = currentQuantity + amount;
                totalWeight += amount;
            }
        }
    }

    public bool Contains(char letter)
    {
        return weightByLetter.ContainsKey(letter);
    }

    public char? GetRandom(Random? random = null)
    {
        if (totalWeight <= 0)
        {
            return null;
        }

        var selectedWeight = (random ?? Random.Shared).Next(totalWeight);
        var cumulativeWeight = 0;

        foreach ((var letter, var weight) in weightByLetter)
        {
            cumulativeWeight += weight;

            if (selectedWeight < cumulativeWeight)
            {
                return letter;
            }
        }

        throw new UnreachableException($"A letter should always be selected.");
    }
}
