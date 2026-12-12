using System;

namespace Menedzer_Kolekcji_Multimediow.Modele
{
    // Klasa reprezentująca film w kolekcji multimediów
    public class Film : Pozycja_Multimedialna
    {
        private string _Rezyser = string.Empty;
        private uint _Czas_Trwania_Minuty;

        public string Rezyser
        {
            get
            {
                return _Rezyser;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Reżyser nie może być pusty.");
                }
                _Rezyser = value.Trim();
            }
        }

        public uint Czas_Trwania_Minuty
        {
            get
            {
                return _Czas_Trwania_Minuty;
            }
            set
            {
                if (value < 1 || value > 1000)
                {
                    throw new ArgumentOutOfRangeException(nameof(Czas_Trwania_Minuty), "Czas trwania filmu musi wynosić od 1 do 1000 minut.");
                }
                _Czas_Trwania_Minuty = value;
            }
        }

        public override string Typ_Pozycji
        {
            get
            {
                return "Film";
            }
        }

        public override string Dodatkowe_Informacje
        {
            get
            {
                return $"Reż. {Rezyser}, {Czas_Trwania_Minuty} min";
            }
        }

        public Film(
            string tytul,
            uint rok_wydania,
            string gatunek,
            Rodzaj_Nosnika nosnik,
            string rezyser,
            uint czas_trwania_minuty,
            int id = 0,
            DateTime? data_dodania = null)
            : base(tytul, rok_wydania, gatunek, nosnik, id, data_dodania)
        {
            Rezyser = rezyser;
            Czas_Trwania_Minuty = czas_trwania_minuty;
        }

        public override string Pobierz_Opis_Szczegolowy()
        {
            return $"[FILM] {Tytul} ({Rok_Wydania})\n" +
                   $"Reżyser: {Rezyser}\n" +
                   $"Czas trwania: {Czas_Trwania_Minuty} min\n" +
                   $"Gatunek: {Gatunek} | Nośnik: {Nazwa_Nosnika}\n" +
                   $"Ocena: {Tekst_Oceny} | Status: {Status_Wypozyczenia}";
        }

        public override string Pobierz_Krotki_Opis()
        {
            return $"{base.Pobierz_Krotki_Opis()} | Reż. {Rezyser} ({Czas_Trwania_Minuty} min)";
        }
    }
}