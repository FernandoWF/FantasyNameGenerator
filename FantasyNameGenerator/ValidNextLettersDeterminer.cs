namespace FantasyNameGenerator;

/*
 * Consonant weight rules for non-primary letters based on frequency in English
 * - cdfhlmnprst receive more weight if always added
 * - jqxz always receive the lowest weight, regardless of being always added or not
 */

internal static class ValidNextLettersDeterminer
{
    private static readonly Dictionary<char, Func<string, WeightedLetters>> DeterminerByLetter = new()
    {
        { 'a', DetermineNextAfterA },
        { 'b', DetermineNextAfterB },
        { 'c', DetermineNextAfterC },
        { 'd', DetermineNextAfterD },
        { 'e', DetermineNextAfterE },
        { 'f', DetermineNextAfterF },
        { 'g', DetermineNextAfterG },
        { 'h', DetermineNextAfterH },
        { 'i', DetermineNextAfterI },
        { 'j', DetermineNextAfterJ },
        { 'k', DetermineNextAfterK },
        { 'l', DetermineNextAfterL },
        { 'm', DetermineNextAfterM },
        { 'n', DetermineNextAfterN },
        { 'o', DetermineNextAfterO },
        { 'p', DetermineNextAfterP },
        { 'q', DetermineNextAfterQ },
        { 'r', DetermineNextAfterR },
        { 's', DetermineNextAfterS },
        { 't', DetermineNextAfterT },
        { 'u', DetermineNextAfterU },
        { 'v', DetermineNextAfterV },
        { 'w', DetermineNextAfterW },
        { 'x', DetermineNextAfterX },
        { 'y', DetermineNextAfterY },
        { 'z', DetermineNextAfterZ },
    };

    public static WeightedLetters Determine(string partialName)
    {
        if (partialName == string.Empty)
        {
            return new(Letters.All);
        }

        var currentLetter = partialName[^1];
        if (DeterminerByLetter.TryGetValue(currentLetter, out var determiner))
        {
            return determiner(partialName);
        }

        throw new ArgumentOutOfRangeException(nameof(partialName), $"Invalid letter: {currentLetter}.");
    }

    private static WeightedLetters DetermineNextAfterA(string partialName)
    {
        return DetermineNextAfterVowel(partialName, 'a', "eiou");
    }

    private static WeightedLetters DetermineNextAfterB(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight("hlr");
        letters.AddWithLowerWeight("wy");
        var lowestWeightLetters = "j";

        if (partialName.IsSecondLastCharacterVowelOrY())
        {
            letters.AddWithLowerWeight("bcdfgkmnpstv");
            lowestWeightLetters += "qz";
        }

        letters.AddWithLowerWeight(lowestWeightLetters);

        return letters;
    }

    private static WeightedLetters DetermineNextAfterC(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight("hlr");
        letters.AddWithLowerWeight("y");
        var lowestWeightLetters = "z";

        if (partialName.IsSecondLastCharacterVowelOrY() || partialName.IsSecondLastCharacterSmoothLinkingConsonant())
        {
            letters.AddWithLowerWeight("bcdfgkmnpstvw");
            lowestWeightLetters += "jq";
        }

        letters.AddWithLowerWeight(lowestWeightLetters);

        return letters;
    }

    private static WeightedLetters DetermineNextAfterD(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight("hr");
        letters.AddWithLowerWeight("vwy");
        var lowestWeightLetters = "jz";

        if (partialName.IsSecondLastCharacterVowelOrY())
        {
            letters.AddWithLowerWeight("bcdfgklmnpst");
            lowestWeightLetters += "q";
        }
        else if (partialName.IsThirdLastCharacterVowelOrY())
        {
            if (partialName.IsSecondLastCharacterEqualTo('d'))
            {
                letters.AddWithLowerWeight("l");
            }
            else if (partialName.IsSecondLastCharacterSmoothLinkingConsonant())
            {
                letters.AddWithLowerWeight("bcfgklmnpst");
                lowestWeightLetters += "q";
            }
        }

        letters.AddWithLowerWeight(lowestWeightLetters);

        return letters;
    }

    private static WeightedLetters DetermineNextAfterE(string partialName)
    {
        return DetermineNextAfterVowel(partialName, 'e', "aiou");
    }

    private static WeightedLetters DetermineNextAfterF(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight("hlr");
        letters.AddWithLowerWeight("wy");
        var lowestWeightLetters = "j";

        if (partialName.IsSecondLastCharacterVowelOrY()
            || (partialName.IsThirdLastCharacterVowelOrY() && partialName.IsSecondLastCharacterSmoothLinkingConsonant()))
        {
            letters.AddWithLowerWeight("bcdfgkmnpstv");
            lowestWeightLetters += "qxz";
        }

        letters.AddWithLowerWeight(lowestWeightLetters);

        return letters;
    }

    private static WeightedLetters DetermineNextAfterG(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight("hlnr");
        letters.AddWithLowerWeight("wy");

        if (partialName.IsSecondLastCharacterVowelOrY()
            || (partialName.IsThirdLastCharacterVowelOrY() && partialName.IsSecondLastCharacterSmoothLinkingConsonant()))
        {
            letters.AddWithLowerWeight("bcdfgkmpstv");
            letters.AddWithLowerWeight("jqxz");
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterH(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight(partialName.IsSecondLastCharacterDifferentFrom('w') ? "wy" : "y");

        if (partialName.IsSecondLastCharacterVowelOrY())
        {
            letters.AddWithLowerWeight("bcdfgklmnprstv");
            letters.AddWithLowerWeight("jqxz");
            return letters;
        }

        if (partialName.IsSecondLastCharacterEqualTo('n') && partialName.IsThirdLastCharacterVowelOrY())
        {
            letters.AddWithLowerWeight("fglrst");
            return letters;
        }

        void AddFittingLetters(string allPossibleLetters)
        {
            var lettersToAdd = partialName.IsThirdLastCharacterVowelOrY() || partialName.IsThirdLastCharacterSmoothLinkingConsonant()
                ? allPossibleLetters
                : "lr";

            letters.AddWithLowerWeight(lettersToAdd);
        }

        if (partialName.IsSecondLastCharacterEqualTo('g') && partialName.IsThirdLastCharacterDifferentFrom('g'))
        {
            AddFittingLetters("flnrst");
            return letters;
        }

        if (partialName.IsSecondLastCharacterEqualTo('s') && partialName.IsThirdLastCharacterDifferentFrom('s'))
        {
            AddFittingLetters("fglnrt");
            return letters;
        }

        if (partialName.IsSecondLastCharacterEqualTo('t') && partialName.IsThirdLastCharacterDifferentFrom('t'))
        {
            AddFittingLetters("fglnrs");
            return letters;
        }

        if ((partialName.IsSecondLastCharacterEqualTo('c') && partialName.IsThirdLastCharacterDifferentFrom('c'))
            || (partialName.IsSecondLastCharacterEqualTo('k') && partialName.IsThirdLastCharacterDifferentFrom('k'))
            || (partialName.IsSecondLastCharacterEqualTo('p') && partialName.IsThirdLastCharacterDifferentFrom('p')))
        {
            AddFittingLetters("fglnrst");
            return letters;
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterI(string partialName)
    {
        return DetermineNextAfterVowel(partialName, 'i', "aeou");
    }

    private static WeightedLetters DetermineNextAfterJ(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);

        if (partialName.Length == 1)
        {
            letters.AddWithLowerWeight("h");
        }

        letters.AddWithLowerWeight("wy");

        if (partialName.IsSecondLastCharacterVowelOrY())
        {
            letters.AddWithLowerWeight("bcdfghklmnprstv");
            letters.AddWithLowerWeight("qxz");
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterK(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight("hlnr");
        letters.AddWithLowerWeight("wy");

        if (partialName.Length == 1)
        {
            letters.AddWithLowerWeight("sv");
            letters.AddWithLowerWeight("z");
        }
        else if (partialName.IsSecondLastCharacterVowel() || partialName.IsSecondLastCharacterSmoothLinkingConsonant() || partialName.IsSecondLastCharacterEqualTo('c'))
        {
            letters.AddWithLowerWeight("bcdfgkmpstv");
            letters.AddWithLowerWeight("jqz");
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterL(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);

        if (partialName.Length == 1 || partialName.IsSecondLastCharacterVowelOrY() || partialName.IsSecondLastCharacterEqualTo('r'))
        {
            letters.AddWithLowerWeight("h");
        }

        letters.AddWithLowerWeight(partialName.IsSecondLastCharacterVowelOrY() || partialName.IsSecondLastCharacterEqualTo('w') ? "wy" : "y");

        if (partialName.IsSecondLastCharacterVowelOrY() || partialName.IsSecondLastCharacterEqualToAny('r', 'w'))
        {
            letters.AddWithLowerWeight("bcdfgklmnprstv");
            letters.AddWithLowerWeight("jqxz");
        }
        else if (partialName.IsSecondLastCharacterEqualTo('h'))
        {
            letters.AddWithLowerWeight("ls");
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterM(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight("wy");

        if (partialName.Length == 1)
        {
            letters.AddWithLowerWeight("bn");
        }
        else if (partialName.IsSecondLastCharacterVowelOrY())
        {
            letters.AddWithLowerWeight("bcdfghklmnprstv");
            letters.AddWithLowerWeight("jqxz");
        }
        else if (partialName.IsThirdLastCharacterVowelOrY() && partialName.IsSecondLastCharacterEqualTo('r'))
        {
            letters.AddWithLowerWeight("bcdfghklnprstv");
            letters.AddWithLowerWeight("jqxz");
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterN(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight("wy");

        if (partialName.Length == 1 || partialName.IsSecondLastCharacterVowelOrY() || partialName.IsSecondLastCharacterEqualToAny('h', 'w'))
        {
            letters.AddWithLowerWeight("bcdfghklmnprstv");
            letters.AddWithLowerWeight("jqxz");
        }
        else if (partialName.IsThirdLastCharacterVowelOrY() && partialName.IsSecondLastCharacterEqualTo('r'))
        {
            letters.AddWithLowerWeight("bcdfghklmprstv");
            letters.AddWithLowerWeight("jqxz");
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterO(string partialName)
    {
        return DetermineNextAfterVowel(partialName, 'o', "aeiu");
    }

    private static WeightedLetters DetermineNextAfterP(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight(partialName.IsSecondLastCharacterDifferentFrom('p') ? "fhlrs" : "flrs");
        letters.AddWithLowerWeight("wy");

        if (partialName.IsSecondLastCharacterVowelOrY())
        {
            letters.AddWithLowerWeight("bcdgkmnptv");
            letters.AddWithLowerWeight("jqxz");
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterQ(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight("wy");
        letters.IncreaseWeight("u", amount: 3);

        if (partialName.IsSecondLastCharacterVowelOrY()
            || (partialName.IsThirdLastCharacterVowel() && partialName.IsSecondLastCharacterSmoothLinkingConsonant()))
        {
            letters.AddWithLowerWeight("s");
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterR(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);

        if (partialName.Length == 1 || partialName.IsSecondLastCharacterVowelOrY() || partialName.IsThirdLastCharacterVowelOrY())
        {
            letters.AddWithLowerWeight("h");
        }

        letters.AddWithLowerWeight(partialName.IsSecondLastCharacterDifferentFrom('w') ? "wy" : "y");

        if (partialName.IsSecondLastCharacterVowelOrY())
        {
            letters.AddWithLowerWeight("bcdfgklmnprstv");
            letters.AddWithLowerWeight("jqxz");
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterS(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight(partialName.IsSecondLastCharacterDifferentFrom('t') || partialName.IsThirdLastCharacterVowelOrY() ? "ht" : "h");
        letters.AddWithLowerWeight("wy");

        if (partialName.Length == 1 || (partialName.IsThirdLastCharacterVowelOrY() && partialName.IsSecondLastCharacterSmoothLinkingConsonant()))
        {
            letters.AddWithLowerWeight("bcdfgklmnprv");
            letters.AddWithLowerWeight("jq");
        }
        else if (partialName.IsSecondLastCharacterVowelOrY())
        {
            letters.AddWithLowerWeight("bcdfgklmnprsv");
            letters.AddWithLowerWeight("jqxz");
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterT(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight(partialName.IsSecondLastCharacterDifferentFrom('t') ? "hlrs" : "lrs");
        letters.AddWithLowerWeight("wy");
        var lowestWeightLetters = "z";

        if (partialName.IsSecondLastCharacterVowelOrY())
        {
            letters.AddWithLowerWeight("bcdfgkmnptv");
            lowestWeightLetters += "jq";
        }
        else if (partialName.IsThirdLastCharacterVowelOrY() && partialName.IsSecondLastCharacterSmoothLinkingConsonant())
        {
            letters.AddWithLowerWeight("bcdfgkmnpv");
            lowestWeightLetters += "jq";
        }

        letters.AddWithLowerWeight(lowestWeightLetters);

        return letters;
    }

    private static WeightedLetters DetermineNextAfterU(string partialName)
    {
        var letters = DetermineNextAfterVowel(partialName, 'u', "aeio");
        letters.IncreaseWeightWhenExisting(Letters.Vowels, amount: 11);

        return letters;
    }

    private static WeightedLetters DetermineNextAfterV(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight("hlr");
        letters.AddWithLowerWeight("wy");

        if (partialName.IsSecondLastCharacterVowelOrY())
        {
            letters.AddWithLowerWeight("bcdfgkmnpstv");
            letters.AddWithLowerWeight("jqxz");
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterW(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);

        if (partialName.Length == 1
            || partialName.IsSecondLastCharacterEqualToAny('a', 'e', 'i', 'o', 'y')
            || (partialName.IsSecondLastCharacterConsonant() && (partialName.IsThirdLastCharacterVowelOrY() || partialName.IsFourthLastCharacterVowelOrY())))
        {
            letters.AddWithLowerWeight("hr");
        }

        letters.AddWithLowerWeight("y");

        if (partialName.IsSecondLastCharacterEqualToAny('a', 'e', 'i', 'o', 'y'))
        {
            letters.AddWithLowerWeight("bcdfgklmnpstv");
            letters.AddWithLowerWeight("jqxz");
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterX(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight("y");

        if (partialName.IsSecondLastCharacterVowelOrY())
        {
            letters.AddWithLowerWeight("bcdfgklmnpstvw");
            letters.AddWithLowerWeight("jq");
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterY(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);

        if (partialName.IsSecondLastCharacterDifferentFrom('y'))
        {
            letters.AddWithLowerWeight("bcdfghklmnprstvwy");
        }
        else
        {
            letters.AddWithLowerWeight("bcdfghklmnprstvw");
        }

        letters.AddWithLowerWeight("jqxz");

        return letters;
    }

    private static WeightedLetters DetermineNextAfterZ(string partialName)
    {
        var letters = new WeightedLetters(Letters.Vowels);
        letters.AddWithLowerWeight("h");

        // L have less weight than H because ZH should be more common than ZL
        if (partialName.IsSecondLastCharacterDifferentFrom('j'))
        {
            letters.AddWithLowerWeight("l");
        }

        letters.AddWithLowerWeight("wy");

        if (partialName.IsSecondLastCharacterVowelOrY())
        {
            letters.AddWithLowerWeight("bcdfgkmnprtvz");

            // Z does not have lowest weight because it will just form a ZZ
            letters.AddWithLowerWeight("jq");
        }

        return letters;
    }

    private static WeightedLetters DetermineNextAfterVowel(string partialName, char vowel, string otherVowels)
    {
        var letters = new WeightedLetters(Letters.Consonants);

        if (partialName.Length == 1 || partialName.IsSecondLastCharacterConsonant())
        {
            letters.AddWithLowerWeight(Letters.Vowels);
        }
        else if (partialName.Length <= 3 || partialName.IsThirdLastCharacterConsonant() || partialName.IsFourthLastCharacterConsonant())
        {
            letters.AddWithLowerWeight(partialName.IsSecondLastCharacterEqualTo(vowel) ? otherVowels : Letters.Vowels);
        }

        return letters;
    }
}
