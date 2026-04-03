using EvidencePojisteni;

// Nastavení konzole při startu
UzivatelskeRozhrani.NastavKonzoli();

var evidence         = new Evidence();
var spravaPojistence = new SpravaPojistence(evidence);
var aplikace         = new Aplikace(spravaPojistence);

aplikace.Spust();
