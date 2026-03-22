namespace Basics_0.Services;

using System.Text;

public class StringFormatter
{
    private string _prefix = "DEFAULT";

    public string FormatName(string firstName, string lastName)
    {
        string fullName = $"{firstName} {lastName}";
        return $"{_prefix}: {fullName}";
    }

    public void SetPrefix(string prefix) => _prefix = prefix;

    public static string RepeatString(string input, int count)
    {
        var builder = new StringBuilder(input.Length * count);
        for (int i = 0; i < count; i++)
        {
            builder.Append(input);
        }
        return builder.ToString();
    }
}
