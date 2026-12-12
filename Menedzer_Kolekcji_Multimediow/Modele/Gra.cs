using System;

namespace Menedzer_Kolekcji_Multimediow.Modele
{
    // Klasa reprezentująca grę w kolekcji multimediów
    public class Gra : Pozycja_Multimedialna
    {
        private string _Platforma = string.Empty;
        private uint _Wiek_Pegi;

        public string Platforma
        {
            get
            {
                return _Platforma;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Platforma nie może być pusta.");
                }
                _Platforma = value.Trim();
            }
        }

        public uint Wiek_Pegi
        {
            get
            {
                return _Wiek_Pegi;
            }
            set
            {
                if (value < 3 || value > 18)
                {
                    throw new ArgumentOutOfRangeException(nameof(Wiek_Pegi), "Ograniczenie wiekowe PEGI musi wynosić od 3 do 18.");
                }
                _Wiek_Pegi = value;
            }
        }

        public override string Typ_Pozycji
        {
            get
            {
                return "Gra";
            }
        }

        public override string Dodatkowe_Informacje
        {
            get
            {
                return $"Platforma: {Platforma}, PEGI {Wiek_Pegi}+";
            }
        }

        public Gra(
            string tytul,
            uint rok_wydania,
            string gatunek,
            Rodzaj_Nosnika nosnik,
            string platforma,
            uint wiek_pegi,
            int id = 0,
            DateTime? data_dodania = null)
            : base(tytul, rok_wydania, gatunek, nosnik, id, data_dodania)
        {
            Platforma = platforma;
            Wiek_Pegi = wiek_pegi;
        }

        public override string Pobierz_Opis_Szczegolowy()
        {
            return $"[GRA] {Tytul} ({Rok_Wydania})\n" +
                   $"Platforma: {Platforma}\n" +
                   $"PEGI: {Wiek_Pegi}+\n" +
                   $"Gatunek: {Gatunek} | Nośnik: {Nazwa_Nosnika}\n" +
                   $"Ocena: {Tekst_Oceny} | Status: {Status_Wypozyczenia}";
        }

        public override string Pobierz_Krotki_Opis()
        {
            return $"{base.Pobierz_Krotki_Opis()} | {Platforma} (PEGI {Wiek_Pegi}+)";
        }
    }
}