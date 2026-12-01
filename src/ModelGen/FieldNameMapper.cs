using System.Text;

namespace ModelGen;

public static class FieldNameMapper
{
    public static bool TryTransform(string fieldName, out string csharpName)
    {
        var words = fieldName.Split("_");

        foreach (var word in words)
        {
            if (word == "")
            {
                csharpName = "";
                return false;
            }
        }

        var sb = new StringBuilder();

        foreach (var word in words)
        {
            sb.Append(Capitalize(word));
        }

        csharpName = sb.ToString();
        return true;
    }

    private static string Capitalize(string word) => char.ToUpperInvariant(word[0]) + word[1..];
}
