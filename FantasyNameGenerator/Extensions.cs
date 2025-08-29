namespace FantasyNameGenerator;

internal static class Extensions
{
    public static bool IsVowel(this char value)
    {
        return value is 'a' or 'e' or 'i' or 'o' or 'u';
    }

    public static bool IsVowelOrY(this char value)
    {
        return value is 'a' or 'e' or 'i' or 'o' or 'u' or 'y';
    }

    public static bool IsConsonant(this char value)
    {
        return value is 'b' or 'c' or 'd' or 'f' or 'g' or 'h' or 'j' or 'k' or 'l' or 'm' or 'n' or 'p' or 'q' or 'r' or 's' or 't' or 'v' or 'w' or 'x' or 'y' or 'z';
    }

    public static bool IsSmoothLinkingConsonant(this char value)
    {
        return value is 'h' or 'l' or 'n' or 'r' or 's' or 'w' or 'y' or 'z';
    }

    public static bool IsSecondLastCharacterVowel(this string value)
    {
        return value.Length > 1 && value[^2].IsVowel();
    }

    public static bool IsSecondLastCharacterVowelOrY(this string value)
    {
        return value.Length > 1 && value[^2].IsVowelOrY();
    }

    public static bool IsSecondLastCharacterConsonant(this string value)
    {
        return value.Length > 1 && value[^2].IsConsonant();
    }

    public static bool IsSecondLastCharacterSmoothLinkingConsonant(this string value)
    {
        return value.Length > 1 && value[^2].IsSmoothLinkingConsonant();
    }

    public static bool IsSecondLastCharacterEqualTo(this string value, char character)
    {
        return value.Length > 1 && value[^2] == character;
    }

    public static bool IsSecondLastCharacterEqualToAny(this string value, params char[] characters)
    {
        return value.Length > 1 && characters.Contains(value[^2]);
    }

    public static bool IsSecondLastCharacterDifferentFrom(this string value, char character)
    {
        return value.Length < 2 || value[^2] != character;
    }

    public static bool IsThirdLastCharacterVowel(this string value)
    {
        return value.Length > 2 && value[^3].IsVowel();
    }

    public static bool IsThirdLastCharacterVowelOrY(this string value)
    {
        return value.Length > 2 && value[^3].IsVowelOrY();
    }

    public static bool IsThirdLastCharacterConsonant(this string value)
    {
        return value.Length > 2 && value[^3].IsConsonant();
    }

    public static bool IsThirdLastCharacterSmoothLinkingConsonant(this string value)
    {
        return value.Length > 2 && value[^3].IsSmoothLinkingConsonant();
    }

    public static bool IsThirdLastCharacterDifferentFrom(this string value, char character)
    {
        return value.Length < 3 || value[^3] != character;
    }

    public static bool IsFourthLastCharacterVowelOrY(this string value)
    {
        return value.Length > 3 && value[^4].IsVowelOrY();
    }

    public static bool IsFourthLastCharacterConsonant(this string value)
    {
        return value.Length > 3 && value[^4].IsConsonant();
    }
}
