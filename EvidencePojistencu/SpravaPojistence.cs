using System;
using System.Collections.Generic;

namespace EvidencePojisteni
{
    // Zodpovědnost: business logika – přidání, vyhledání, editace, smazání pojištěnce
    class SpravaPojistence
    {
        private readonly Evidence evidence;

        public SpravaPojistence(Evidence evidence)
        {
            this.evidence = evidence;
        }

        public void PridatPojistence(string jmeno, string prijmeni, DateTime datumNarozeni, string telefon)
        {
            var novyPojistenec = new Pojistenec(jmeno, prijmeni, datumNarozeni, telefon);
            evidence.Pridat(novyPojistenec);
        }

        public List<Pojistenec> VratSerazenySeznam()
        {
            return evidence.VratSerazene();
        }

        public List<Pojistenec> Vyhledat(string hledanyText)
        {
            string textMalymi = hledanyText.ToLower();

            return evidence.VratVsechny().FindAll(pojistenec =>
                pojistenec.Jmeno.ToLower().Contains(textMalymi) ||
                pojistenec.Prijmeni.ToLower().Contains(textMalymi) ||
                pojistenec.Telefon.Contains(hledanyText));
        }

        public bool EditovatPojistence(int indexVSerazenemSeznamu, string jmeno, string prijmeni, DateTime datumNarozeni, string telefon)
        {
            var serazenySeznam = evidence.VratSerazene();

            if (indexVSerazenemSeznamu < 0 || indexVSerazenemSeznamu >= serazenySeznam.Count)
                return false;

            var vybranyPojistenec = serazenySeznam[indexVSerazenemSeznamu];
            vybranyPojistenec.Jmeno          = jmeno;
            vybranyPojistenec.Prijmeni        = prijmeni;
            vybranyPojistenec.DatumNarozeni   = datumNarozeni;
            vybranyPojistenec.Telefon         = telefon;

            return true;
        }

        public bool SmazatPojistence(int indexVSerazenemSeznamu)
        {
            var serazenySeznam = evidence.VratSerazene();

            if (indexVSerazenemSeznamu < 0 || indexVSerazenemSeznamu >= serazenySeznam.Count)
                return false;

            evidence.Odebrat(serazenySeznam[indexVSerazenemSeznamu]);
            return true;
        }

        public bool JeSeznamPrazdny()
        {
            return evidence.VratVsechny().Count == 0;
        }
    }
}
