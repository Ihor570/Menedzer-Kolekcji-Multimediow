using System;

namespace Menedzer_Kolekcji_Multimediow.Modele
{
    // Klasa reprezentująca album muzyczny w kolekcji
    public class Muzyka : Pozycja_Multimedialna
    {
        private string _Wykonawca = string.Empty;
        private uint _Liczba_Utworow;

        public string Wykonawca
        {
            get
            {
                return _Wykonawca;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Wykonawca nie może być pusty.");
                }
                _Wykonawca = value.Trim();
            }
        }

        public uint Liczba_Utworow
        {
            get
            {
                return _Liczba_Utworow;
            }
            set
            {
                if (value < 1 || value > 500)
                {
                    throw new ArgumentOutOfRangeException(nameof(Liczba_Utworow), "Liczba utworów musi wynosić od 1 do 500.");
                }
                _Liczba_Utworow = value;
            }
        }

        public override string Typ_Pozycji
        {
            get
            {
                return "Muzyka";
            }
        }

        public override string Dodatkowe_Informacje
        {
            get
            {
                return $"Wyk. {Wykonawca}, {Liczba_Utworow} utw.";
            }
        }

        public Muzyka(
            string tytul,
            uint rok_wydania,
            string gatunek,
            Rodzaj_Nosnika nosnik,
            string wykonawca,
            uint liczba_utworow,
            int id = 0,
            DateTime? data_dodania = null)
            : base(tytul, rok_wydania, gatunek, nosnik, id, data_dodania)
        {
            Wykonawca = wykonawca;
            Liczba_Utworow = liczba_utworow;
        }

        public override string Pobierz_Opis_Szczegolowy()
        {
            return $"[MUZYKA] {Tytul} ({Rok_Wydania})\n" +
                   $"Wykonawca: {Wykonawca}\n" +
                   $"Liczba utworów: {Liczba_Utworow}\n" +
                   $"Gatunek: {Gatunek} | Nośnik: {Nazwa_Nosnika}\n" +
                   $"Ocena: {Tekst_Oceny} | Status: {Status_Wypozyczenia}";
        }

        public override string Pobierz_Krotki_Opis()
        {
            return $"{base.Pobierz_Krotki_Opis()} | Wyk. {Wykonawca} ({Liczba_Utworow} utw.)";
        }
    }
}