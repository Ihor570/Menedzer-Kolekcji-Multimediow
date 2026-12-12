using System;

namespace Menedzer_Kolekcji_Multimediow.Modele
{
    // Klasa reprezentująca ocenę i recenzję wybranej pozycji
    public class Recenzja
    {
        private string _Autor = string.Empty;
        private uint _Ocena;
        private string _Tresc = string.Empty;

        public int Id { get; set; }
        public int Id_Pozycji { get; set; }
        public string Tytul_Pozycji { get; set; } = string.Empty;

        public string Autor
        {
            get
            {
                return _Autor;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Autor recenzji nie może być pusty.");
                }
                _Autor = value.Trim();
            }
        }

        public uint Ocena
        {
            get
            {
                return _Ocena;
            }
            set
            {
                if (value < 1 || value > 10)
                {
                    throw new ArgumentOutOfRangeException(nameof(Ocena), "Ocena musi wynosić od 1 do 10.");
                }
                _Ocena = value;
            }
        }

        public string Tresc
        {
            get
            {
                return _Tresc;
            }
            set
            {
                _Tresc = value?.Trim() ?? string.Empty;
            }
        }

        public DateTime Data_Dodania { get; set; }

        public string Data_Tekst
        {
            get
            {
                return Data_Dodania.ToString("yyyy-MM-dd");
            }
        }

        public Recenzja(
            int id_pozycji,
            string autor,
            uint ocena,
            string tresc = "",
            int id = 0,
            DateTime? data_dodania = null,
            string tytul_pozycji = "")
        {
            Id = id;
            Id_Pozycji = id_pozycji;
            Autor = autor;
            Ocena = ocena;
            Tresc = tresc;
            Data_Dodania = data_dodania ?? DateTime.Now;
            Tytul_Pozycji = tytul_pozycji;
        }

        public override string ToString()
        {
            return $"{Autor}: {Ocena}/10 ({Data_Tekst})";
        }
    }
}