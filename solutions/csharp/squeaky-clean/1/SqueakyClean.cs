using System.Security.Claims;
using System.Text;
public static class Identifier
{
    public static string Clean(string identifier)
    {
        StringBuilder builder = new StringBuilder();
        bool kebab = false;
        foreach (var c in identifier)
        {
            if (c == ' ')
            {
                builder.Append('_');
            }
            else if (char.IsControl(c))
            {
                builder.Append("CTRL");
            }
            else if (c == '-')
            {
                kebab = true;
            }

            else
            {
                if (kebab)
                {
                    builder.Append(char.ToUpper(c));
                    kebab = false;
                }
                else
                {
                    if (char.IsLetter(c) && !(c >= 'α' && c <= 'ω'))
                    {
                        builder.Append(c);
                    }
                }
            }
        }
        return builder.ToString();
    }
}