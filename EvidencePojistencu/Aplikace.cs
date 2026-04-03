using System;

namespace EvidencePojisteni
{
    // Zodpovědnost: řídí tok aplikace – propojuje UI (Konzole) s logikou (SpravaPojistence)
    class Aplikace
    {
        private readonly SpravaPojistence spravaPojistence;

        public Aplikace(SpravaPojistence spravaPojistence)
        {
            this.spravaPojistence = spravaPojistence;
        }

        public void Spust()
        {
            bool aplikaceBezi = true;

            while (aplikaceBezi)
            {
                UzivatelskeRozhrani.VypisMenu();

                int? vybranaVolba = null;
                if (int.TryParse(Console.ReadLine(), out int nactenaVolba))
                    vybranaVolba = nactenaVolba;

                switch (vybranaVolba)
                {
                    case 1: Pridani(); break;
                    case 2: VypsatVsechny(); break;
                    case 3: Vyhledani(); break;
                    case 4: Editace(); break;
                    case 5: Mazani(); break;
                    case 6: aplikaceBezi = false; break;
                    default:
                        UzivatelskeRozhrani.VypisChybu("Neplatná volba! Zadej číslo 1–6.");
                        UzivatelskeRozhrani.CekejNaKlavesu();
                        break;
                }
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("\n  Na shledanou!\n");
            Console.ResetColor();
        }

        // ===== AKCE =====

        /// <summary>
        /// Průvodce přidáním nového pojištěnce – krok po kroku s možností vrátit se zpět.
        /// Krok 1: Jméno → Krok 2: Příjmení → Krok 3: Datum narození → Krok 4: Telefon.
        /// Zadáním 'zpet' se vždy vrátíš o jeden krok zpět. Na kroku 1 se akce zruší.
        /// </summary>
        void Pridani()
        {
            const int celkemKroku = 4;

            string? jmeno    = null;
            string? prijmeni = null;
            DateTime? datum  = null;
            string? telefon  = null;

            // Stavový automat – krok říká kde jsme, zpět ho dekrementuje
            int krok = 1;
            while (krok <= celkemKroku)
            {
                UzivatelskeRozhrani.VypisNadpisAkce("Přidat pojištěnce");
                VypisZadaneHodnoty(jmeno, prijmeni, datum, krok);
                UzivatelskeRozhrani.VypisKrok(krok, celkemKroku, NazevKroku(krok));

                switch (krok)
                {
                    case 1:
                        jmeno = UzivatelskeRozhrani.NactiJmeno("Jméno");
                        if (jmeno == null)
                        {
                            UzivatelskeRozhrani.VypisInfo("Akce zrušena.");
                            UzivatelskeRozhrani.CekejNaKlavesu();
                            return; // Na prvním kroku celou akci ukončíme
                        }
                        break;

                    case 2:
                        prijmeni = UzivatelskeRozhrani.NactiJmeno("Příjmení");
                        if (prijmeni == null) { krok--; continue; } // zpět na jméno
                        break;

                    case 3:
                        datum = UzivatelskeRozhrani.NactiDatumNarozeni();
                        if (datum == null) { krok--; continue; } // zpět na příjmení
                        break;

                    case 4:
                        telefon = UzivatelskeRozhrani.NactiTelefon();
                        if (telefon == null) { krok--; continue; } // zpět na datum
                        break;
                }

                krok++; // Vše ok – jdeme na další krok
            }

            // Všechny kroky dokončeny – uložíme
            spravaPojistence.PridatPojistence(jmeno!, prijmeni!, datum!.Value, telefon!);
            UzivatelskeRozhrani.VypisUspech("Pojištěnec byl úspěšně přidán.");
            UzivatelskeRozhrani.CekejNaKlavesu();
        }

        /// <summary>Vrátí název kroku podle jeho čísla.</summary>
        string NazevKroku(int krok) => krok switch
        {
            1 => "Jméno",
            2 => "Příjmení",
            3 => "Datum narození",
            4 => "Telefon",
            _ => ""
        };

        /// <summary>Vypíše již zadané hodnoty nad aktuálním krokem jako přehled průběhu.</summary>
        void VypisZadaneHodnoty(string? jmeno, string? prijmeni, DateTime? datum, int aktualniKrok)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            if (aktualniKrok > 1 && jmeno    != null) Console.WriteLine($"  Jméno:    {jmeno}");
            if (aktualniKrok > 2 && prijmeni != null) Console.WriteLine($"  Příjmení: {prijmeni}");
            if (aktualniKrok > 3 && datum    != null) Console.WriteLine($"  Datum:    {datum:dd.MM.yyyy}");
            if (aktualniKrok > 1) Console.WriteLine();
            Console.ResetColor();
        }

        void VypsatVsechny()
        {
            UzivatelskeRozhrani.VypisNadpisAkce("Seznam pojištěnců");
            UzivatelskeRozhrani.VypisSeznamPojistencu(spravaPojistence.VratSerazenySeznam());
            UzivatelskeRozhrani.CekejNaKlavesu();
        }

        void Vyhledani()
        {
            UzivatelskeRozhrani.VypisNadpisAkce("Vyhledat pojištěnce");

            string hledanyText = UzivatelskeRozhrani.NactiText("Hledat");
            if (hledanyText == null) return;

            var nalezeniPojistenci = spravaPojistence.Vyhledat(hledanyText);

            if (nalezeniPojistenci.Count == 0)
                UzivatelskeRozhrani.VypisInfo("Žádný pojištěnec nenalezen.");
            else
            {
                UzivatelskeRozhrani.VypisUspech($"Nalezeno: {nalezeniPojistenci.Count}");
                UzivatelskeRozhrani.VypisSeznamPojistencu(nalezeniPojistenci);
            }

            UzivatelskeRozhrani.CekejNaKlavesu();
        }

        void Editace()
        {
            UzivatelskeRozhrani.VypisNadpisAkce("Editovat pojištěnce");

            if (spravaPojistence.JeSeznamPrazdny())
            {
                UzivatelskeRozhrani.VypisInfo("Seznam je prázdný.");
                UzivatelskeRozhrani.CekejNaKlavesu();
                return;
            }

            UzivatelskeRozhrani.VypisSeznamPojistencu(spravaPojistence.VratSerazenySeznam());

            int? vybraneCislo = UzivatelskeRozhrani.NactiCislo("Vyber číslo pojištěnce");
            if (vybraneCislo == null) { UzivatelskeRozhrani.CekejNaKlavesu(); return; }

            Console.WriteLine();
            string? jmeno = UzivatelskeRozhrani.NactiJmeno("Jméno");
            if (jmeno == null) { UzivatelskeRozhrani.VypisInfo("Editace zrušena."); UzivatelskeRozhrani.CekejNaKlavesu(); return; }

            string? prijmeni = UzivatelskeRozhrani.NactiJmeno("Příjmení");
            if (prijmeni == null) { UzivatelskeRozhrani.VypisInfo("Editace zrušena."); UzivatelskeRozhrani.CekejNaKlavesu(); return; }

            DateTime? datumNarozeni = UzivatelskeRozhrani.NactiDatumNarozeni();
            if (datumNarozeni == null) { UzivatelskeRozhrani.VypisInfo("Editace zrušena."); UzivatelskeRozhrani.CekejNaKlavesu(); return; }

            string? telefon = UzivatelskeRozhrani.NactiTelefon();
            if (telefon == null) { UzivatelskeRozhrani.VypisInfo("Editace zrušena."); UzivatelskeRozhrani.CekejNaKlavesu(); return; }

            bool uspech = spravaPojistence.EditovatPojistence(
                vybraneCislo.Value - 1, jmeno!, prijmeni!, datumNarozeni!.Value, telefon!);

            if (uspech)
                UzivatelskeRozhrani.VypisUspech("Pojištěnec byl úspěšně upraven.");
            else
                UzivatelskeRozhrani.VypisChybu("Číslo mimo rozsah.");

            UzivatelskeRozhrani.CekejNaKlavesu();
        }

        void Mazani()
        {
            UzivatelskeRozhrani.VypisNadpisAkce("Smazat pojištěnce");

            if (spravaPojistence.JeSeznamPrazdny())
            {
                UzivatelskeRozhrani.VypisInfo("Seznam je prázdný.");
                UzivatelskeRozhrani.CekejNaKlavesu();
                return;
            }

            UzivatelskeRozhrani.VypisSeznamPojistencu(spravaPojistence.VratSerazenySeznam());

            int? vybraneCislo = UzivatelskeRozhrani.NactiCislo("Vyber číslo pojištěnce ke smazání");
            if (vybraneCislo == null) { UzivatelskeRozhrani.CekejNaKlavesu(); return; }

            bool uspech = spravaPojistence.SmazatPojistence(vybraneCislo.Value - 1);

            if (uspech)
                UzivatelskeRozhrani.VypisUspech("Pojištěnec byl úspěšně smazán.");
            else
                UzivatelskeRozhrani.VypisChybu("Číslo mimo rozsah.");

            UzivatelskeRozhrani.CekejNaKlavesu();
        }
    }
}
