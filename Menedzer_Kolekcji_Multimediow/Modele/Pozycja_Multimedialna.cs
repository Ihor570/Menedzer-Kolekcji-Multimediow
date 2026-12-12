using System;
using System.Globalization;

namespace Menedzer_Kolekcji_Multimediow.Modele
{
    // Abstrakcyjna klasa bazowa dla wszystkich pozycji w kolekcji multimediów
    public abstract class Pozycja_Multimedialna : I_Ocenialny, I_Wypozyczalny, IComparable<Pozycja_Multimedialna>
    {
        private string _Tytul = string.Empty;
        private uint _Rok_Wydania;
        private string _Gatunek = string.Empty;
        private double _Srednia_Ocena;
        private int _Liczba_Recenzji;
        private string _Wypozyczony_Komu = string.Empty;

        public int Id { get; set; }

        public string Tytul
        {
            get
            {
                return _Tytul;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Tytuł nie może być pusty.");
                }
                _Tytul = value.Trim();
            }
        }

        public uint Rok_Wydania
        {
            get
            {
                return _Rok_Wydania;
            }
            set
            {
                uint maksymalny_rok = (uint)(DateTime.Now.Year + 2);
                if (value < 1888 || value > maksymalny_rok)
                {
                    throw new ArgumentOutOfRangeException(nameof(Rok_Wydania), $"Rok wydania musi mieścić się w przedziale 1888–{maksymalny_rok}.");
                }
                _Rok_Wydania = value;
            }
        }

        public string Gatunek
        {
            get
            {
                return _Gatunek;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _Gatunek = "Inny";
                }
                else
                {
                    _Gatunek = value.Trim();
                }
            }
        }

        public Rodzaj_Nosnika Nosnik { get; set; }
        public DateTime Data_Dodania { get; protected set; }

        public double Srednia_Ocena
        {
            get
            {
                return _Srednia_Ocena;
            }
        }

        public int Liczba_Recenzji
        {
            get
            {
                return _Liczba_Recenzji;
            }
        }

        public string Tekst_Oceny
        {
            get
            {
                if (_Liczba_Recenzji == 0)
                {
                    return "Brak";
                }
                return $"{_Srednia_Ocena.ToString("0.0", CultureInfo.CurrentCulture)}/10 ({_Liczba_Recenzji})";
            }
        }

        public string Wypozyczony_Komu
        {
            get
            {
                return _Wypozyczony_Komu;
            }
        }

        public bool Czy_Wypozyczony
        {
            get
            {
                return !string.IsNullOrWhiteSpace(_Wypozyczony_Komu);
            }
        }

        public string Status_Wypozyczenia
        {
            get
            {
                if (Czy_Wypozyczony)
                {
                    return $"Pożyczony: {_Wypozyczony_Komu}";
                }
                return "Dostępny";
            }
        }

        public string Nazwa_Nosnika
        {
            get
            {
                if (Nosnik == Rodzaj_Nosnika.Fizyczny)
                {
                    return "Fizyczny";
                }
                return "Cyfrowy";
            }
        }

        public string Pelna_Nazwa
        {
            get
            {
                return $"[{Id}] {Tytul} ({Typ_Pozycji})";
            }
        }

        public abstract string Typ_Pozycji { get; }
        public abstract string Dodatkowe_Informacje { get; }

        protected Pozycja_Multimedialna(string tytul, uint rok_wydania, string gatunek, Rodzaj_Nosnika nosnik, int id = 0, DateTime? data_dodania = null)
        {
            Id = id;
            Tytul = tytul;
            Rok_Wydania = rok_wydania;
            Gatunek = gatunek;
            Nosnik = nosnik;
            Data_Dodania = data_dodania ?? DateTime.Now;
        }

        // Aktualizuje średnią ocen oraz liczbę recenzji pozycji
        public void Ustaw_Podsumowanie_Ocen(double srednia_ocena, int liczba_recenzji)
        {
            _Srednia_Ocena = srednia_ocena;
            _Liczba_Recenzji = liczba_recenzji;
        }

        // Ustawia osobę, której aktualnie pożyczono pozycję
        public void Ustaw_Wypozyczenie(string wypozyczony_komu)
        {
            _Wypozyczony_Komu = wypozyczony_komu ?? string.Empty;
        }

        public abstract string Pobierz_Opis_Szczegolowy();

        public virtual string Pobierz_Krotki_Opis()
        {
            return $"{Typ_Pozycji}: {Tytul} ({Rok_Wydania}) - {Nazwa_Nosnika}";
        }

        public int CompareTo(Pozycja_Multimedialna? inna_pozycja)
        {
            if (inna_pozycja is null)
            {
                return 1;
            }
            return string.Compare(Tytul, inna_pozycja.Tytul, StringComparison.CurrentCultureIgnoreCase);
        }

        public override string ToString()
        {
            return Pelna_Nazwa;
        }
    }
}