using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace EvidencePojisteni
{
    // Zodpovědnost: pouze komunikace s uživatelem – výpisy, čtení vstupů, barvy
    static class UzivatelskeRozhrani
    {
        // Minimální a maximální šířka menu
        private const int MinSirka = 50;
        private const int MaxSirka = 80;

        // Dynamická šířka – přizpůsobí se oknu konzole, ale drží se v rozumných mezích
        private static int SirkaMenu =>
            Math.Max(MinSirka, Math.Min(MaxSirka, Console.WindowWidth - 6));

        // ===== NASTAVENÍ KONZOLE =====

        /// <summary>
        /// Nastaví konzoli při spuštění aplikace – minimální velikost okna, titulek a kódování.
        /// Volat jednou na začátku v Program.cs.
        /// </summary>
        public static void NastavKonzoli()
        {
            Console.Title = "Evidence pojištěnců";
            Console.OutputEncoding = Encoding.UTF8;

            // Nastavení minimální velikosti okna (pouze na Windows)
            if (OperatingSystem.IsWindows())
            {
                try
                {
                    int minSirkaOkna  = MinSirka + 10;
                    int minVyskaOkna  = 30;

                    if (Console.WindowWidth  < minSirkaOkna)  Console.WindowWidth  = minSirkaOkna;
                    if (Console.WindowHeight < minVyskaOkna)  Console.WindowHeight = minVyskaOkna;

                    // Buffer musí být aspoň tak velký jako okno
                    if (Console.BufferWidth  < Console.WindowWidth)  Console.BufferWidth  = Console.WindowWidth;
                    if (Console.BufferHeight < Console.WindowHeight) Console.BufferHeight = Console.WindowHeight;
                }
                catch
                {
                    // Pokud nastavení selže (např. v terminálu který to nepodporuje), jedeme dál
                }
            }
        }

        // ===== MENU =====

        public static void VypisMenu()
        {
            Console.Clear();
            VypisHorniBorder();
            VypisRadekNadpisu("  EVIDENCE POJIŠTĚNCŮ");
            VypisStredniSeparator();
            VypisPolozkuMenu("1", "Přidat pojištěnce",   ConsoleColor.Green);
            VypisPolozkuMenu("2", "Vypsat pojištěnce",   ConsoleColor.Cyan);
            VypisPolozkuMenu("3", "Vyhledat pojištěnce", ConsoleColor.Cyan);
            VypisPolozkuMenu("4", "Editovat pojištěnce", ConsoleColor.Yellow);
            VypisPolozkuMenu("5", "Smazat pojištěnce",   ConsoleColor.Red);
            VypisStredniSeparator();
            VypisPolozkuMenu("6", "Konec",               ConsoleColor.DarkGray);
            VypisDolniBorder();
            Console.Write("  Vyber funkci [1–6]: ");
        }

        public static void VypisNadpisAkce(string nazevAkce)
        {
            Console.Clear();
            VypisHorniBorder();
            VypisRadekNadpisu($"  {nazevAkce.ToUpper()}");
            VypisDolniBorder();
            Console.WriteLine();
        }

        // ===== ZPRÁVY =====

        public static void VypisChybu(string chybovaZprava)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n    {chybovaZprava}");
            Console.ResetColor();
        }

        public static void VypisUspech(string uspesnaZprava)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n    {uspesnaZprava}");
            Console.ResetColor();
        }

        public static void VypisInfo(string zprava)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"\n    {zprava}");
            Console.ResetColor();
        }

        public static void VypisKrok(int cisloKroku, int celkemKroku, string nazevKroku)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  Krok {cisloKroku}/{celkemKroku}: {nazevKroku}");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  (nebo 'zpet' pro vrácení kroku)");
            Console.ResetColor();
            Console.WriteLine();
        }

        public static void CekejNaKlavesu()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n  Stiskni libovolnou klávesu pro pokračování...");
            Console.ResetColor();
            Console.ReadKey();
        }

        // ===== NAČÍTÁNÍ VSTUPŮ S PODPOROU "ZPET" =====

        // Vrátí null = uživatel zadal "zpet"
        public static string? NactiJmeno(string popisPole)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write($"  {popisPole}: ");
                Console.ResetColor();
                string zadanyText = Console.ReadLine()?.Trim() ?? "";

                if (zadanyText.ToLower() == "zpet") return null;

                if (Validator.JeJmenoPlatne(zadanyText))
                    return zadanyText;

                VypisChybu($"{popisPole} může obsahovat pouze písmena (ne číslice ani speciální znaky).");
            }
        }

        public static string? NactiText(string popisPole)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write($"  {popisPole}: ");
                Console.ResetColor();
                string zadanyText = Console.ReadLine()?.Trim() ?? "";

                if (zadanyText.ToLower() == "zpet") return null;

                if (Validator.JeTextPlatny(zadanyText))
                    return zadanyText;

                VypisChybu($"{popisPole} nesmí být prázdné.");
            }
        }

        public static DateTime? NactiDatumNarozeni()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("  Datum narození (dd.mm.rrrr): ");
                Console.ResetColor();
                string zadanyText = Console.ReadLine()?.Trim() ?? "";

                if (zadanyText.ToLower() == "zpet") return null;

                if (DateTime.TryParseExact(zadanyText, "d.M.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime datum))
                {
                    if (Validator.JeDatumNarozeniPlatny(datum))
                        return datum;

                    VypisChybu("Datum musí být v minulosti a max. 120 let zpět.");
                }
                else
                {
                    VypisChybu("Neplatný formát data. Zadej ve formátu dd.mm.rrrr (např. 15.3.1990).");
                }
            }
        }

        public static string? NactiTelefon()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("  Telefon (9–12 číslic): ");
                Console.ResetColor();
                string zadanyTelefon = Console.ReadLine()?.Trim() ?? "";

                if (zadanyTelefon.ToLower() == "zpet") return null;

                if (Validator.JeTelefonPlatny(zadanyTelefon))
                    return zadanyTelefon;

                VypisChybu("Telefon musí obsahovat 9 až 12 číslic (např. 603123456).");
            }
        }

        public static int? NactiCislo(string vyzva)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"  {vyzva}: ");
            Console.ResetColor();

            if (int.TryParse(Console.ReadLine(), out int cislo))
                return cislo;

            VypisChybu("Neplatný vstup – zadej číslo.");
            return null;
        }

        // ===== VÝPIS SEZNAMU =====

        public static void VypisSeznamPojistencu(List<Pojistenec> seznam)
        {
            if (seznam.Count == 0)
            {
                VypisInfo("Seznam je prázdný.");
                return;
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  {"#",-4} {"Jméno a Příjmení",-26} {"Věk",-6} {"Narozen",-13} {"Telefon"}");
            Console.WriteLine("  " + new string('─', SirkaMenu + 8));
            Console.ResetColor();

            for (int i = 0; i < seznam.Count; i++)
            {
                var p = seznam[i];
                Console.ForegroundColor = i % 2 == 0 ? ConsoleColor.White : ConsoleColor.Gray;
                Console.WriteLine($"  {i + 1,-4} {p.Prijmeni + " " + p.Jmeno,-26} {p.Vek,-6} {p.DatumNarozeni.ToString("dd.MM.yyyy"),-13} {p.Telefon}");
            }

            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('─', SirkaMenu + 8));
            Console.WriteLine($"  Celkem: {seznam.Count} pojištěnec/ů");
            Console.ResetColor();
        }

        // ===== PRIVÁTNÍ HELPERY PRO KRESLENÍ BORDERU =====

        private static void VypisHorniBorder()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("\n  ╔" + new string('═', SirkaMenu) + "╗");
            Console.ResetColor();
        }

        private static void VypisDolniBorder()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ╚" + new string('═', SirkaMenu) + "╝");
            Console.ResetColor();
        }

        private static void VypisStredniSeparator()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ╠" + new string('═', SirkaMenu) + "╣");
            Console.ResetColor();
        }

        private static void VypisRadekNadpisu(string text)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write("  ║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(text.PadRight(SirkaMenu));
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("║");
            Console.ResetColor();
        }

        private static void VypisPolozkuMenu(string cislo, string popis, ConsoleColor barvaTextu)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write("  ║    ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("[");
            Console.ForegroundColor = barvaTextu;
            Console.Write(cislo);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("]  ");
            Console.ForegroundColor = barvaTextu;
            Console.Write(popis.PadRight(SirkaMenu - 9));
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("║");
            Console.ResetColor();
        }
    }
}
