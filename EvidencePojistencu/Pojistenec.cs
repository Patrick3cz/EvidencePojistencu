using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace EvidencePojisteni
{
    /// <summary>
    /// Reprezentuje jednoho pojištěnce v evidenci.
    /// Třída sama hlídá platnost svých dat – nelze vytvořit pojištěnce s neplatnými hodnotami.
    /// </summary>
    class Pojistenec
    {
        private string jmeno = string.Empty;
        private string prijmeni = string.Empty;
        private DateTime datumNarozeni;
        private string telefon = string.Empty;

        // ===== VLASTNOSTI S OCHRANOU =====

        /// <summary>
        /// Křestní jméno pojištěnce. Může obsahovat pouze písmena, mezery a pomlčky.
        /// </summary>
        /// <exception cref="ArgumentException">Vyhodí výjimku pokud jméno obsahuje číslice nebo neplatné znaky.</exception>
        public string Jmeno
        {
            get => jmeno;
            set
            {
                if (!JeJmenoPlatne(value))
                    throw new ArgumentException("Jméno může obsahovat pouze písmena, mezery a pomlčky.");
                jmeno = value.Trim();
            }
        }

        /// <summary>
        /// Příjmení pojištěnce. Může obsahovat pouze písmena, mezery a pomlčky.
        /// </summary>
        /// <exception cref="ArgumentException">Vyhodí výjimku pokud příjmení obsahuje číslice nebo neplatné znaky.</exception>
        public string Prijmeni
        {
            get => prijmeni;
            set
            {
                if (!JeJmenoPlatne(value))
                    throw new ArgumentException("Příjmení může obsahovat pouze písmena, mezery a pomlčky.");
                prijmeni = value.Trim();
            }
        }

        /// <summary>
        /// Datum narození pojištěnce. Musí být v minulosti a maximálně 120 let zpět.
        /// </summary>
        /// <exception cref="ArgumentException">Vyhodí výjimku pokud datum je v budoucnosti nebo příliš dávno.</exception>
        public DateTime DatumNarozeni
        {
            get => datumNarozeni;
            set
            {
                if (!JeDatumPlatny(value))
                    throw new ArgumentException("Datum narození musí být v minulosti a maximálně 120 let zpět.");
                datumNarozeni = value;
            }
        }

        /// <summary>
        /// Telefonní číslo pojištěnce. Musí obsahovat 9 až 12 číslic.
        /// </summary>
        /// <exception cref="ArgumentException">Vyhodí výjimku pokud telefon obsahuje jiné znaky nebo má špatnou délku.</exception>
        public string Telefon
        {
            get => telefon;
            set
            {
                if (!JeTelefonPlatny(value))
                    throw new ArgumentException("Telefon musí obsahovat 9 až 12 číslic.");
                telefon = value.Trim();
            }
        }

        /// <summary>
        /// Věk pojištěnce vypočítaný z data narození. Automaticky se aktualizuje každý rok.
        /// </summary>
        public int Vek
        {
            get
            {
                var dnes = DateTime.Today;
                int vek = dnes.Year - datumNarozeni.Year;
                if (datumNarozeni.Date > dnes.AddYears(-vek))
                    vek--;
                return vek;
            }
        }

        // ===== KONSTRUKTOR =====

        /// <summary>
        /// Vytvoří nového pojištěnce. Všechny hodnoty jsou validovány při vytvoření.
        /// </summary>
        /// <param name="jmeno">Křestní jméno – pouze písmena.</param>
        /// <param name="prijmeni">Příjmení – pouze písmena.</param>
        /// <param name="datumNarozeni">Datum narození – musí být v minulosti.</param>
        /// <param name="telefon">Telefonní číslo – 9 až 12 číslic.</param>
        /// <exception cref="ArgumentException">Vyhodí výjimku pokud jakákoliv hodnota není platná.</exception>
        public Pojistenec(string jmeno, string prijmeni, DateTime datumNarozeni, string telefon)
        {
            // Přiřazení přes vlastnosti – validace proběhne automaticky
            Jmeno          = jmeno;
            Prijmeni       = prijmeni;
            DatumNarozeni  = datumNarozeni;
            Telefon        = telefon;
        }

        /// <summary>
        /// Vrátí textovou reprezentaci pojištěnce ve formátu: Jméno Příjmení, X let (dd.MM.yyyy), tel: XXXXXXXXX
        /// </summary>
        public override string ToString()
        {
            return $"{Jmeno} {Prijmeni}, {Vek} let ({DatumNarozeni:dd.MM.yyyy}), tel: {Telefon}";
        }

        // ===== PRIVÁTNÍ VALIDAČNÍ METODY =====
        // Validace je součástí třídy – funguje i bez externího Validatoru

        /// <summary>
        /// Ověří zda je jméno nebo příjmení platné – pouze písmena, mezery a pomlčky.
        /// </summary>
        private static bool JeJmenoPlatne(string hodnota)
        {
            if (string.IsNullOrWhiteSpace(hodnota)) return false;
            return Regex.IsMatch(hodnota.Trim(), @"^[\p{L}\s\-]+$");
        }

        /// <summary>
        /// Ověří zda je datum narození platné – v minulosti, max. 120 let zpět.
        /// </summary>
        private static bool JeDatumPlatny(DateTime datum)
        {
            return datum <= DateTime.Today && datum >= DateTime.Today.AddYears(-120);
        }

        /// <summary>
        /// Ověří zda je telefonní číslo platné – 9 až 12 číslic.
        /// </summary>
        private static bool JeTelefonPlatny(string hodnota)
        {
            return !string.IsNullOrWhiteSpace(hodnota)
                && hodnota.Trim().All(char.IsDigit)
                && hodnota.Trim().Length >= 9
                && hodnota.Trim().Length <= 12;
        }
    }
}
