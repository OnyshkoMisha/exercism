using System;
using System.Text;

public static class Identifier
{   
    
    private static bool IsGreekLowercase(char c) => (c >= 'α' && c <= 'ω');
    
    public static string Clean(string identifier)
    {
        
        StringBuilder cleanString = new StringBuilder();
        
        bool isAfterDash = false;
        foreach (char c in identifier)
        {
            
            cleanString.Append(c switch
                {
                    _ when IsGreekLowercase(c) => default, 
                    _ when isAfterDash => char.ToUpperInvariant(c),
                    _ when char.IsWhiteSpace(c) => '_',
                    _ when char.IsControl(c) => "CTRL",
                    _ when char.IsLetter(c) => c,
                    _ => default,
                }
                
            );
            
            isAfterDash = c.Equals('-');
        }
          
        return cleanString.ToString();
    }
}