using System;

namespace Menedzer_Kolekcji_Multimediow.Modele
{
    // Klasa reprezentująca pojedyncze wypożyczenie pozycji znajomemu
    public class Wypozyczenie
    {
        private string _Osoba = string.Empty;
        private string _Uwagi = string.Empty;

        public int Id { get; set; }
        public int Id_Pozycji { get; set; }
        public string Tytul_Pozycji { get; set; } = string.Empty;

        public string Osoba
        {
            get
            {
                return _Osoba;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Nazwa osoby wypożyczającej nie może być pusta.");
                }
                _Osoba = value.Trim();
            }
        }

        public DateTime Data_Wypozyczenia { get; set; }
        public DateTime? Data_Zwrotu { get; set; }

        public string Uwagi
        {
            get
            {
                return _Uwagi;
            }
            set
            {
                _Uwagi = value?.Trim() ?? string.Empty;
            }
        }

        public bool Czy_Zwrocono
        {
            get
            {
                return Data_Zwrotu.HasValue;
            }
        }

        public string Data_Wypozyczenia_Tekst
        {
            get
            {
                return Data_Wypozyczenia.ToString("yyyy-MM-dd");
            }
        }

        public string Data_Zwrotu_Tekst
        {
            get
            {
                if (Data_Zwrotu.HasValue)
                {
                    return Data_Zwrotu.Value.ToString("yyyy-MM-dd");
                }
                return "W trakcie";
            }
        }

        public string Status_Tekst
        {
            get
            {
                if (Czy_Zwrocono)
                {
                    return "Zwrócono";
                }
                return "Aktywne";
            }
        }

        public Wypozyczenie(
            int id_pozycji,
            string osoba,
            DateTime? data_wypozyczenia = null,
            DateTime? data_zwrotu = null,
            string uwagi = "",
            int id = 0,
            string tytul_pozycji = "")
        {
            Id = id;
            Id_Pozycji = id_pozycji;
            Osoba = osoba;
            Data_Wypozyczenia = data_wypozyczenia ?? DateTime.Now;
            Data_Zwrotu = data_zwrotu;
            Uwagi = uwagi;
            Tytul_Pozycji = tytul_pozycji;
        }

        // Oznacza wypożyczenie jako zwrócone
        public void Oznacz_Jako_Zwrocone(DateTime? data_zwrotu = null)
        {
            Data_Zwrotu = data_zwrotu ?? DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Osoba} - {Status_Tekst} ({Data_Wypozyczenia_Tekst})";
        }
    }
}