using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace EvidencePojisteni
{
    /// <summary>
    /// Zodpovědnost: pouze ověřuje správnost vstupních dat.
    /// </summary>
    static class Validator
    {
        // Regex zkompilovaný jednou při startu – rychlejší než Regex.IsMatch() při každém volání
        private static readonly Regex RegexJmeno = new Regex(
            @"^[\p{L}\s\-]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant
        );

        public static bool JeTextPlatny(string text)
        {
            return !string.IsNullOrWhiteSpace(text);
        }

        // Jméno/příjmení nesmí obsahovat číslice ani speciální znaky – jen písmena, mezery, pomlčky
        public static bool JeJmenoPlatne(string jmeno)
        {
            if (string.IsNullOrWhiteSpace(jmeno)) return false;
            return RegexJmeno.IsMatch(jmeno.Trim());
        }

        public static bool JeDatumNarozeniPlatny(DateTime datum)
        {
            return datum <= DateTime.Today && datum >= DateTime.Today.AddYears(-120);
        }

        public static bool JeTelefonPlatny(string telefon)
        {
            return !string.IsNullOrWhiteSpace(telefon)
                && telefon.All(char.IsDigit)
                && telefon.Length >= 9 && telefon.Length <= 12;
        }
    }
}
