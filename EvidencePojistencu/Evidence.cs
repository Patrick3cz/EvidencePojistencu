using System.Collections.Generic;
using System.Linq;

namespace EvidencePojisteni
{
    /// <summary>
    /// Uchovává seznam pojištěnců v paměti aplikace.
    /// Zodpovědná pouze za uložení a základní operace se seznamem – žádná business logika.
    /// </summary>
    class Evidence
    {
        private List<Pojistenec> seznamPojistencu = new List<Pojistenec>();

        /// <summary>
        /// Přidá nového pojištěnce do evidence.
        /// </summary>
        /// <param name="novyPojistenec">Pojištěnec který má být přidán.</param>
        public void Pridat(Pojistenec novyPojistenec)
        {
            seznamPojistencu.Add(novyPojistenec);
        }

        /// <summary>
        /// Odebere pojištěnce z evidence podle reference na objekt.
        /// </summary>
        /// <param name="pojistenecKSmazani">Pojištěnec který má být odebrán.</param>
        /// <returns>True pokud byl pojištěnec nalezen a odebrán, jinak false.</returns>
        public bool Odebrat(Pojistenec pojistenecKSmazani)
        {
            return seznamPojistencu.Remove(pojistenecKSmazani);
        }

        /// <summary>
        /// Vrátí všechny pojištěnce v původním (neseřazeném) pořadí.
        /// </summary>
        public List<Pojistenec> VratVsechny()
        {
            return seznamPojistencu;
        }

        /// <summary>
        /// Vrátí nový seznam pojištěnců seřazený abecedně podle příjmení a jména.
        /// Původní seznam zůstane nezměněn.
        /// </summary>
        public List<Pojistenec> VratSerazene()
        {
            return seznamPojistencu
                .OrderBy(pojistenec => pojistenec.Prijmeni)
                .ThenBy(pojistenec => pojistenec.Jmeno)
                .ToList();
        }
    }
}
