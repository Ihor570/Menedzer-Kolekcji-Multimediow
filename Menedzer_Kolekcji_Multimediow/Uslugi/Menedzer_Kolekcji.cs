using Menedzer_Kolekcji_Multimediow.Baza;
using Menedzer_Kolekcji_Multimediow.Modele;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Menedzer_Kolekcji_Multimediow.Uslugi
{
    // Klasa logiki biznesowej zarządzająca kolekcją, recenzjami i wypożyczeniami
    public class Menedzer_Kolekcji
    {
        private readonly Baza_Danych _Baza_Danych;
        private readonly Repozytorium_Multimediow _Repozytorium;

        public string Sciezka_Bazy
        {
            get
            {
                return _Baza_Danych.Sciezka_Pliku;
            }
        }

        public Menedzer_Kolekcji()
        {
            _Baza_Danych = new Baza_Danych();
            _Baza_Danych.Inicjalizuj_Baze();
            _Repozytorium = new Repozytorium_Multimediow(_Baza_Danych);
        }

        // Pobiera listę pozycji z uwzględnieniem wyszukiwania, filtrów i sortowania
        public List<Pozycja_Multimedialna> Pobierz_Pozycje(
            string szukany_tekst = "",
            string filtr_typu = "Wszystkie",
            string filtr_nosnika = "Wszystkie",
            bool tylko_wypozyczone = false,
            string sortowanie = "Najnowsze")
        {
            List<Pozycja_Multimedialna> wszystkie = _Repozytorium.Pobierz_Wszystkie_Pozycje();
            IEnumerable<Pozycja_Multimedialna> wynik = wszystkie;

            if (!string.IsNullOrWhiteSpace(filtr_typu) && filtr_typu != "Wszystkie")
            {
                wynik = wynik.Where(p => p.Typ_Pozycji == filtr_typu);
            }

            if (!string.IsNullOrWhiteSpace(filtr_nosnika) && filtr_nosnika != "Wszystkie")
            {
                wynik = wynik.Where(p => p.Nazwa_Nosnika == filtr_nosnika);
            }

            if (tylko_wypozyczone)
            {
                wynik = wynik.Where(p => p.Czy_Wypozyczony);
            }

            if (!string.IsNullOrWhiteSpace(szukany_tekst))
            {
                string fraza = szukany_tekst.Trim();
                wynik = wynik.Where(p =>
                    p.Tytul.Contains(fraza, StringComparison.CurrentCultureIgnoreCase) ||
                    p.Gatunek.Contains(fraza, StringComparison.CurrentCultureIgnoreCase) ||
                    p.Dodatkowe_Informacje.Contains(fraza, StringComparison.CurrentCultureIgnoreCase) ||
                    p.Wypozyczony_Komu.Contains(fraza, StringComparison.CurrentCultureIgnoreCase));
            }

            if (sortowanie == "Tytuł A-Z")
            {
                List<Pozycja_Multimedialna> posortowane = wynik.ToList();
                posortowane.Sort();
                return posortowane;
            }
            else if (sortowanie == "Rok malejąco")
            {
                wynik = wynik.OrderByDescending(p => p.Rok_Wydania).ThenBy(p => p.Tytul);
            }
            else if (sortowanie == "Rok rosnąco")
            {
                wynik = wynik.OrderBy(p => p.Rok_Wydania).ThenBy(p => p.Tytul);
            }
            else if (sortowanie == "Ocena malejąco")
            {
                wynik = wynik.OrderByDescending(p => p.Srednia_Ocena).ThenByDescending(p => p.Liczba_Recenzji);
            }

            return wynik.ToList();
        }

        public int Dodaj_Pozycje(Pozycja_Multimedialna pozycja)
        {
            return _Repozytorium.Dodaj_Pozycje(pozycja);
        }

        public void Aktualizuj_Pozycje(Pozycja_Multimedialna pozycja)
        {
            _Repozytorium.Aktualizuj_Pozycje(pozycja);
        }

        public void Usun_Pozycje(int id_pozycji)
        {
            _Repozytorium.Usun_Pozycje(id_pozycji);
        }

        public List<Recenzja> Pobierz_Recenzje(int? id_pozycji = null)
        {
            return _Repozytorium.Pobierz_Recenzje(id_pozycji);
        }

        public int Dodaj_Recenzje(int id_pozycji, string autor, uint ocena, string tresc)
        {
            Recenzja nowa_recenzja = new Recenzja(id_pozycji, autor, ocena, tresc);
            return _Repozytorium.Dodaj_Recenzje(nowa_recenzja);
        }

        public void Usun_Recenzje(int id_recenzji)
        {
            _Repozytorium.Usun_Recenzje(id_recenzji);
        }

        public List<Wypozyczenie> Pobierz_Wypozyczenia(int? id_pozycji = null, bool tylko_aktywne = false)
        {
            return _Repozytorium.Pobierz_Wypozyczenia(id_pozycji, tylko_aktywne);
        }

        // Rejestruje nowe wypożyczenie po sprawdzeniu, czy pozycja jest dostępna
        public int Wypozycz_Pozycje(int id_pozycji, string osoba, string uwagi = "")
        {
            if (_Repozytorium.Czy_Pozycja_Wypozyczona(id_pozycji))
            {
                throw new InvalidOperationException("Ta pozycja jest już aktualnie wypożyczona. Najpierw oznacz jej zwrot.");
            }

            Wypozyczenie nowe_wypozyczenie = new Wypozyczenie(id_pozycji, osoba, DateTime.Now, null, uwagi);
            return _Repozytorium.Dodaj_Wypozyczenie(nowe_wypozyczenie);
        }

        public void Oznacz_Zwrot(int id_wypozyczenia)
        {
            _Repozytorium.Oznacz_Zwrot(id_wypozyczenia);
        }

        public void Usun_Wypozyczenie(int id_wypozyczenia)
        {
            _Repozytorium.Usun_Wypozyczenie(id_wypozyczenia);
        }

        // Oblicza krótkie podsumowanie statystyk kolekcji na pasek stanu
        public string Pobierz_Statystyki_Tekst()
        {
            List<Pozycja_Multimedialna> pozycje = _Repozytorium.Pobierz_Wszystkie_Pozycje();

            int razem = pozycje.Count;
            int filmy = pozycje.Count(p => p is Film);
            int muzyka = pozycje.Count(p => p is Muzyka);
            int gry = pozycje.Count(p => p is Gra);
            int wypozyczone = pozycje.Count(p => p.Czy_Wypozyczony);

            List<Pozycja_Multimedialna> ocenione = pozycje.Where(p => p.Liczba_Recenzji > 0).ToList();
            string srednia_tekst = ocenione.Count > 0
                ? ocenione.Average(p => p.Srednia_Ocena).ToString("0.0", CultureInfo.CurrentCulture) + "/10"
                : "brak";

            return $"Razem: {razem} (Filmy: {filmy}, Muzyka: {muzyka}, Gry: {gry}) | Wypożyczone: {wypozyczone} | Średnia ocen: {srednia_tekst}";
        }

        // Eksportuje aktualną listę pozycji do pliku CSV (z obsługą polskich znaków)
        public void Eksportuj_Do_Csv(string sciezka_pliku, List<Pozycja_Multimedialna> pozycje)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Id;Typ;Tytul;Rok_Wydania;Gatunek;Nosnik;Szczegoly;Ocena;Status");

            foreach (Pozycja_Multimedialna p in pozycje)
            {
                string linia = string.Join(";",
                    p.Id,
                    Oczysc_Csv(p.Typ_Pozycji),
                    Oczysc_Csv(p.Tytul),
                    p.Rok_Wydania,
                    Oczysc_Csv(p.Gatunek),
                    Oczysc_Csv(p.Nazwa_Nosnika),
                    Oczysc_Csv(p.Dodatkowe_Informacje),
                    Oczysc_Csv(p.Tekst_Oceny),
                    Oczysc_Csv(p.Status_Wypozyczenia));

                sb.AppendLine(linia);
            }

            File.WriteAllText(sciezka_pliku, sb.ToString(), new UTF8Encoding(true));
        }

        private string Oczysc_Csv(string tekst)
        {
            if (string.IsNullOrEmpty(tekst))
            {
                return string.Empty;
            }
            return tekst.Replace(";", ",").Replace("\r", " ").Replace("\n", " ");
        }
    }
}