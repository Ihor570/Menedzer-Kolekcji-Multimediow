using Menedzer_Kolekcji_Multimediow.Modele;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Menedzer_Kolekcji_Multimediow.Baza
{
    // Klasa realizująca operacje CRUD na bazie danych SQLite
    public class Repozytorium_Multimediow
    {
        private readonly Baza_Danych _Baza_Danych;

        public Repozytorium_Multimediow(Baza_Danych baza_danych)
        {
            _Baza_Danych = baza_danych;
        }

        // Pobiera wszystkie pozycje z bazy wraz ze średnią oceną i aktywnym wypożyczeniem
        public List<Pozycja_Multimedialna> Pobierz_Wszystkie_Pozycje()
        {
            List<Pozycja_Multimedialna> lista = new List<Pozycja_Multimedialna>();

            using (SqliteConnection polaczenie = _Baza_Danych.Utworz_Polaczenie())
            {
                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.CommandText = @"
                        SELECT
                            p.Id,
                            p.Typ,
                            p.Tytul,
                            p.Rok_Wydania,
                            p.Gatunek,
                            p.Nosnik,
                            p.Data_Dodania,
                            p.Rezyser,
                            p.Czas_Trwania_Minuty,
                            p.Wykonawca,
                            p.Liczba_Utworow,
                            p.Platforma,
                            p.Wiek_Pegi,
                            COALESCE((SELECT AVG(CAST(r.Ocena AS REAL)) FROM Recenzje r WHERE r.Id_Pozycji = p.Id), 0) AS Srednia_Ocena,
                            (SELECT COUNT(*) FROM Recenzje r WHERE r.Id_Pozycji = p.Id) AS Liczba_Recenzji,
                            COALESCE((SELECT w.Osoba FROM Wypozyczenia w WHERE w.Id_Pozycji = p.Id AND w.Data_Zwrotu IS NULL ORDER BY w.Id DESC LIMIT 1), '') AS Wypozyczony_Komu
                        FROM Pozycje p
                        ORDER BY p.Id DESC;
                    ";

                    using (SqliteDataReader czytnik = polecenie.ExecuteReader())
                    {
                        while (czytnik.Read())
                        {
                            int id = czytnik.GetInt32(0);
                            string typ = czytnik.GetString(1);
                            string tytul = czytnik.GetString(2);
                            uint rok_wydania = Convert.ToUInt32(czytnik.GetInt64(3));
                            string gatunek = czytnik.GetString(4);
                            Rodzaj_Nosnika nosnik = Parsuj_Nosnik(czytnik.GetString(5));
                            DateTime data_dodania = Parsuj_Date(czytnik.GetString(6));

                            Pozycja_Multimedialna? pozycja = null;

                            if (typ == "Film")
                            {
                                string rezyser = czytnik.IsDBNull(7) ? "Nieznany" : czytnik.GetString(7);
                                uint czas_trwania = czytnik.IsDBNull(8) ? 1u : Convert.ToUInt32(czytnik.GetInt64(8));
                                pozycja = new Film(tytul, rok_wydania, gatunek, nosnik, rezyser, czas_trwania, id, data_dodania);
                            }
                            else if (typ == "Muzyka")
                            {
                                string wykonawca = czytnik.IsDBNull(9) ? "Nieznany" : czytnik.GetString(9);
                                uint liczba_utworow = czytnik.IsDBNull(10) ? 1u : Convert.ToUInt32(czytnik.GetInt64(10));
                                pozycja = new Muzyka(tytul, rok_wydania, gatunek, nosnik, wykonawca, liczba_utworow, id, data_dodania);
                            }
                            else if (typ == "Gra")
                            {
                                string platforma = czytnik.IsDBNull(11) ? "PC" : czytnik.GetString(11);
                                uint wiek_pegi = czytnik.IsDBNull(12) ? 3u : Convert.ToUInt32(czytnik.GetInt64(12));
                                pozycja = new Gra(tytul, rok_wydania, gatunek, nosnik, platforma, wiek_pegi, id, data_dodania);
                            }

                            if (pozycja != null)
                            {
                                double srednia_ocena = czytnik.IsDBNull(13) ? 0.0 : czytnik.GetDouble(13);
                                int liczba_recenzji = czytnik.IsDBNull(14) ? 0 : czytnik.GetInt32(14);
                                string wypozyczony_komu = czytnik.IsDBNull(15) ? string.Empty : czytnik.GetString(15);

                                pozycja.Ustaw_Podsumowanie_Ocen(srednia_ocena, liczba_recenzji);
                                pozycja.Ustaw_Wypozyczenie(wypozyczony_komu);

                                lista.Add(pozycja);
                            }
                        }
                    }
                }
            }

            return lista;
        }

        // Dodaje nową pozycję (Film, Muzyka lub Gra) do bazy danych
        public int Dodaj_Pozycje(Pozycja_Multimedialna pozycja)
        {
            using (SqliteConnection polaczenie = _Baza_Danych.Utworz_Polaczenie())
            {
                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.CommandText = @"
                        INSERT INTO Pozycje (
                            Typ, Tytul, Rok_Wydania, Gatunek, Nosnik, Data_Dodania,
                            Rezyser, Czas_Trwania_Minuty, Wykonawca, Liczba_Utworow, Platforma, Wiek_Pegi
                        )
                        VALUES (
                            $typ, $tytul, $rok, $gatunek, $nosnik, $data_dodania,
                            $rezyser, $czas_trwania, $wykonawca, $liczba_utworow, $platforma, $wiek_pegi
                        );
                        SELECT last_insert_rowid();
                    ";

                    Wypelnij_Parametry_Pozycji(polecenie, pozycja);
                    polecenie.Parameters.AddWithValue("$data_dodania", pozycja.Data_Dodania.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));

                    object? wynik = polecenie.ExecuteScalar();
                    int nowe_id = wynik != null ? Convert.ToInt32(wynik) : 0;
                    pozycja.Id = nowe_id;
                    return nowe_id;
                }
            }
        }

        // Aktualizuje dane istniejącej pozycji w bazie
        public void Aktualizuj_Pozycje(Pozycja_Multimedialna pozycja)
        {
            using (SqliteConnection polaczenie = _Baza_Danych.Utworz_Polaczenie())
            {
                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.CommandText = @"
                        UPDATE Pozycje
                        SET
                            Typ = $typ,
                            Tytul = $tytul,
                            Rok_Wydania = $rok,
                            Gatunek = $gatunek,
                            Nosnik = $nosnik,
                            Rezyser = $rezyser,
                            Czas_Trwania_Minuty = $czas_trwania,
                            Wykonawca = $wykonawca,
                            Liczba_Utworow = $liczba_utworow,
                            Platforma = $platforma,
                            Wiek_Pegi = $wiek_pegi
                        WHERE Id = $id;
                    ";

                    Wypelnij_Parametry_Pozycji(polecenie, pozycja);
                    polecenie.Parameters.AddWithValue("$id", pozycja.Id);
                    polecenie.ExecuteNonQuery();
                }
            }
        }

        // Usuwa pozycję z bazy (wraz z powiązanymi recenzjami i wypożyczeniami)
        public void Usun_Pozycje(int id_pozycji)
        {
            using (SqliteConnection polaczenie = _Baza_Danych.Utworz_Polaczenie())
            {
                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.CommandText = "DELETE FROM Pozycje WHERE Id = $id;";
                    polecenie.Parameters.AddWithValue("$id", id_pozycji);
                    polecenie.ExecuteNonQuery();
                }
            }
        }

        // Pobiera recenzje (wszystkie lub tylko dla wybranej pozycji)
        public List<Recenzja> Pobierz_Recenzje(int? id_pozycji = null)
        {
            List<Recenzja> lista = new List<Recenzja>();

            using (SqliteConnection polaczenie = _Baza_Danych.Utworz_Polaczenie())
            {
                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    string filtr = id_pozycji.HasValue ? "WHERE r.Id_Pozycji = $id_pozycji" : string.Empty;

                    polecenie.CommandText = $@"
                        SELECT r.Id, r.Id_Pozycji, r.Autor, r.Ocena, r.Tresc, r.Data_Dodania, p.Tytul
                        FROM Recenzje r
                        INNER JOIN Pozycje p ON p.Id = r.Id_Pozycji
                        {filtr}
                        ORDER BY r.Id DESC;
                    ";

                    if (id_pozycji.HasValue)
                    {
                        polecenie.Parameters.AddWithValue("$id_pozycji", id_pozycji.Value);
                    }

                    using (SqliteDataReader czytnik = polecenie.ExecuteReader())
                    {
                        while (czytnik.Read())
                        {
                            int id = czytnik.GetInt32(0);
                            int poz_id = czytnik.GetInt32(1);
                            string autor = czytnik.GetString(2);
                            uint ocena = Convert.ToUInt32(czytnik.GetInt64(3));
                            string tresc = czytnik.IsDBNull(4) ? string.Empty : czytnik.GetString(4);
                            DateTime data = Parsuj_Date(czytnik.GetString(5));
                            string tytul = czytnik.GetString(6);

                            lista.Add(new Recenzja(poz_id, autor, ocena, tresc, id, data, tytul));
                        }
                    }
                }
            }

            return lista;
        }

        // Dodaje nową recenzję do bazy danych
        public int Dodaj_Recenzje(Recenzja recenzja)
        {
            using (SqliteConnection polaczenie = _Baza_Danych.Utworz_Polaczenie())
            {
                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.CommandText = @"
                        INSERT INTO Recenzje (Id_Pozycji, Autor, Ocena, Tresc, Data_Dodania)
                        VALUES ($id_pozycji, $autor, $ocena, $tresc, $data);
                        SELECT last_insert_rowid();
                    ";

                    polecenie.Parameters.AddWithValue("$id_pozycji", recenzja.Id_Pozycji);
                    polecenie.Parameters.AddWithValue("$autor", recenzja.Autor);
                    polecenie.Parameters.AddWithValue("$ocena", (long)recenzja.Ocena);
                    polecenie.Parameters.AddWithValue("$tresc", recenzja.Tresc);
                    polecenie.Parameters.AddWithValue("$data", recenzja.Data_Dodania.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));

                    object? wynik = polecenie.ExecuteScalar();
                    int nowe_id = wynik != null ? Convert.ToInt32(wynik) : 0;
                    recenzja.Id = nowe_id;
                    return nowe_id;
                }
            }
        }

        // Usuwa wybraną recenzję z bazy
        public void Usun_Recenzje(int id_recenzji)
        {
            using (SqliteConnection polaczenie = _Baza_Danych.Utworz_Polaczenie())
            {
                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.CommandText = "DELETE FROM Recenzje WHERE Id = $id;";
                    polecenie.Parameters.AddWithValue("$id", id_recenzji);
                    polecenie.ExecuteNonQuery();
                }
            }
        }

        // Pobiera historię wypożyczeń (z opcjonalnym filtrowaniem)
        public List<Wypozyczenie> Pobierz_Wypozyczenia(int? id_pozycji = null, bool tylko_aktywne = false)
        {
            List<Wypozyczenie> lista = new List<Wypozyczenie>();

            using (SqliteConnection polaczenie = _Baza_Danych.Utworz_Polaczenie())
            {
                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    List<string> warunki = new List<string>();

                    if (id_pozycji.HasValue)
                    {
                        warunki.Add("w.Id_Pozycji = $id_pozycji");
                        polecenie.Parameters.AddWithValue("$id_pozycji", id_pozycji.Value);
                    }

                    if (tylko_aktywne)
                    {
                        warunki.Add("w.Data_Zwrotu IS NULL");
                    }

                    string klauzula_where = warunki.Count > 0
                        ? "WHERE " + string.Join(" AND ", warunki)
                        : string.Empty;

                    polecenie.CommandText = $@"
                        SELECT w.Id, w.Id_Pozycji, w.Osoba, w.Data_Wypozyczenia, w.Data_Zwrotu, w.Uwagi, p.Tytul
                        FROM Wypozyczenia w
                        INNER JOIN Pozycje p ON p.Id = w.Id_Pozycji
                        {klauzula_where}
                        ORDER BY w.Id DESC;
                    ";

                    using (SqliteDataReader czytnik = polecenie.ExecuteReader())
                    {
                        while (czytnik.Read())
                        {
                            int id = czytnik.GetInt32(0);
                            int poz_id = czytnik.GetInt32(1);
                            string osoba = czytnik.GetString(2);
                            DateTime data_wyp = Parsuj_Date(czytnik.GetString(3));
                            DateTime? data_zwrotu = czytnik.IsDBNull(4) ? null : Parsuj_Date(czytnik.GetString(4));
                            string uwagi = czytnik.IsDBNull(5) ? string.Empty : czytnik.GetString(5);
                            string tytul = czytnik.GetString(6);

                            lista.Add(new Wypozyczenie(poz_id, osoba, data_wyp, data_zwrotu, uwagi, id, tytul));
                        }
                    }
                }
            }

            return lista;
        }

        // Sprawdza, czy pozycja jest aktualnie wypożyczona
        public bool Czy_Pozycja_Wypozyczona(int id_pozycji)
        {
            using (SqliteConnection polaczenie = _Baza_Danych.Utworz_Polaczenie())
            {
                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.CommandText = "SELECT COUNT(*) FROM Wypozyczenia WHERE Id_Pozycji = $id_pozycji AND Data_Zwrotu IS NULL;";
                    polecenie.Parameters.AddWithValue("$id_pozycji", id_pozycji);

                    object? wynik = polecenie.ExecuteScalar();
                    long liczba = wynik != null ? Convert.ToInt64(wynik) : 0;
                    return liczba > 0;
                }
            }
        }

        // Zapisuje nowe wypożyczenie w bazie
        public int Dodaj_Wypozyczenie(Wypozyczenie wypozyczenie)
        {
            using (SqliteConnection polaczenie = _Baza_Danych.Utworz_Polaczenie())
            {
                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.CommandText = @"
                        INSERT INTO Wypozyczenia (Id_Pozycji, Osoba, Data_Wypozyczenia, Data_Zwrotu, Uwagi)
                        VALUES ($id_pozycji, $osoba, $data_wypozyczenia, $data_zwrotu, $uwagi);
                        SELECT last_insert_rowid();
                    ";

                    polecenie.Parameters.AddWithValue("$id_pozycji", wypozyczenie.Id_Pozycji);
                    polecenie.Parameters.AddWithValue("$osoba", wypozyczenie.Osoba);
                    polecenie.Parameters.AddWithValue("$data_wypozyczenia", wypozyczenie.Data_Wypozyczenia.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                    polecenie.Parameters.AddWithValue("$data_zwrotu", wypozyczenie.Data_Zwrotu.HasValue
                        ? wypozyczenie.Data_Zwrotu.Value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                        : DBNull.Value);
                    polecenie.Parameters.AddWithValue("$uwagi", wypozyczenie.Uwagi);

                    object? wynik = polecenie.ExecuteScalar();
                    int nowe_id = wynik != null ? Convert.ToInt32(wynik) : 0;
                    wypozyczenie.Id = nowe_id;
                    return nowe_id;
                }
            }
        }

        // Oznacza wypożyczenie jako zwrócone w bazie
        public void Oznacz_Zwrot(int id_wypozyczenia, DateTime? data_zwrotu = null)
        {
            DateTime data = data_zwrotu ?? DateTime.Now;

            using (SqliteConnection polaczenie = _Baza_Danych.Utworz_Polaczenie())
            {
                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.CommandText = "UPDATE Wypozyczenia SET Data_Zwrotu = $data_zwrotu WHERE Id = $id;";
                    polecenie.Parameters.AddWithValue("$data_zwrotu", data.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                    polecenie.Parameters.AddWithValue("$id", id_wypozyczenia);
                    polecenie.ExecuteNonQuery();
                }
            }
        }

        // Usuwa wpis z historii wypożyczeń
        public void Usun_Wypozyczenie(int id_wypozyczenia)
        {
            using (SqliteConnection polaczenie = _Baza_Danych.Utworz_Polaczenie())
            {
                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.CommandText = "DELETE FROM Wypozyczenia WHERE Id = $id;";
                    polecenie.Parameters.AddWithValue("$id", id_wypozyczenia);
                    polecenie.ExecuteNonQuery();
                }
            }
        }

        // Uzupełnia parametry SQL wspólne oraz specyficzne dla klasy potomnej
        private void Wypelnij_Parametry_Pozycji(SqliteCommand polecenie, Pozycja_Multimedialna pozycja)
        {
            polecenie.Parameters.AddWithValue("$typ", pozycja.Typ_Pozycji);
            polecenie.Parameters.AddWithValue("$tytul", pozycja.Tytul);
            polecenie.Parameters.AddWithValue("$rok", (long)pozycja.Rok_Wydania);
            polecenie.Parameters.AddWithValue("$gatunek", pozycja.Gatunek);
            polecenie.Parameters.AddWithValue("$nosnik", pozycja.Nosnik.ToString());

            if (pozycja is Film film)
            {
                polecenie.Parameters.AddWithValue("$rezyser", film.Rezyser);
                polecenie.Parameters.AddWithValue("$czas_trwania", (long)film.Czas_Trwania_Minuty);
                polecenie.Parameters.AddWithValue("$wykonawca", DBNull.Value);
                polecenie.Parameters.AddWithValue("$liczba_utworow", DBNull.Value);
                polecenie.Parameters.AddWithValue("$platforma", DBNull.Value);
                polecenie.Parameters.AddWithValue("$wiek_pegi", DBNull.Value);
            }
            else if (pozycja is Muzyka muzyka)
            {
                polecenie.Parameters.AddWithValue("$rezyser", DBNull.Value);
                polecenie.Parameters.AddWithValue("$czas_trwania", DBNull.Value);
                polecenie.Parameters.AddWithValue("$wykonawca", muzyka.Wykonawca);
                polecenie.Parameters.AddWithValue("$liczba_utworow", (long)muzyka.Liczba_Utworow);
                polecenie.Parameters.AddWithValue("$platforma", DBNull.Value);
                polecenie.Parameters.AddWithValue("$wiek_pegi", DBNull.Value);
            }
            else if (pozycja is Gra gra)
            {
                polecenie.Parameters.AddWithValue("$rezyser", DBNull.Value);
                polecenie.Parameters.AddWithValue("$czas_trwania", DBNull.Value);
                polecenie.Parameters.AddWithValue("$wykonawca", DBNull.Value);
                polecenie.Parameters.AddWithValue("$liczba_utworow", DBNull.Value);
                polecenie.Parameters.AddWithValue("$platforma", gra.Platforma);
                polecenie.Parameters.AddWithValue("$wiek_pegi", (long)gra.Wiek_Pegi);
            }
            else
            {
                throw new InvalidOperationException("Nieobsługiwany typ pozycji multimedialnej.");
            }
        }

        private Rodzaj_Nosnika Parsuj_Nosnik(string tekst)
        {
            if (Enum.TryParse(tekst, true, out Rodzaj_Nosnika nosnik))
            {
                return nosnik;
            }
            return Rodzaj_Nosnika.Fizyczny;
        }

        private DateTime Parsuj_Date(string tekst)
        {
            if (DateTime.TryParseExact(tekst, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime wynik))
            {
                return wynik;
            }
            if (DateTime.TryParse(tekst, CultureInfo.InvariantCulture, DateTimeStyles.None, out wynik))
            {
                return wynik;
            }
            return DateTime.Now;
        }
    }
}