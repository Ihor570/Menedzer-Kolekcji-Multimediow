using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace Menedzer_Kolekcji_Multimediow.Baza
{
    // Klasa zarządzająca połączeniem i strukturą bazy danych SQLite
    public class Baza_Danych
    {
        private readonly string _Sciezka_Pliku;
        private readonly string _Ciag_Polaczenia;

        public string Sciezka_Pliku
        {
            get
            {
                return _Sciezka_Pliku;
            }
        }

        public Baza_Danych(string nazwa_pliku = "kolekcja_multimediow.db")
        {
            _Sciezka_Pliku = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nazwa_pliku);
            _Ciag_Polaczenia = $"Data Source={_Sciezka_Pliku}";
        }

        // Tworzy i otwiera nowe połączenie z bazą danych
        public SqliteConnection Utworz_Polaczenie()
        {
            SqliteConnection polaczenie = new SqliteConnection(_Ciag_Polaczenia);
            polaczenie.Open();

            // Włączenie obsługi kluczy obcych w SQLite
            using (SqliteCommand polecenie = polaczenie.CreateCommand())
            {
                polecenie.CommandText = "PRAGMA foreign_keys = ON;";
                polecenie.ExecuteNonQuery();
            }

            return polaczenie;
        }

        // Tworzy tabele w bazie, jeśli jeszcze nie istnieją
        public void Inicjalizuj_Baze()
        {
            using (SqliteConnection polaczenie = Utworz_Polaczenie())
            {
                using (SqliteCommand polecenie = polaczenie.CreateCommand())
                {
                    polecenie.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Pozycje (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Typ TEXT NOT NULL,
                            Tytul TEXT NOT NULL,
                            Rok_Wydania INTEGER NOT NULL,
                            Gatunek TEXT NOT NULL,
                            Nosnik TEXT NOT NULL,
                            Data_Dodania TEXT NOT NULL,
                            Rezyser TEXT,
                            Czas_Trwania_Minuty INTEGER,
                            Wykonawca TEXT,
                            Liczba_Utworow INTEGER,
                            Platforma TEXT,
                            Wiek_Pegi INTEGER
                        );

                        CREATE TABLE IF NOT EXISTS Recenzje (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Id_Pozycji INTEGER NOT NULL,
                            Autor TEXT NOT NULL,
                            Ocena INTEGER NOT NULL,
                            Tresc TEXT NOT NULL,
                            Data_Dodania TEXT NOT NULL,
                            FOREIGN KEY (Id_Pozycji) REFERENCES Pozycje(Id) ON DELETE CASCADE
                        );

                        CREATE TABLE IF NOT EXISTS Wypozyczenia (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Id_Pozycji INTEGER NOT NULL,
                            Osoba TEXT NOT NULL,
                            Data_Wypozyczenia TEXT NOT NULL,
                            Data_Zwrotu TEXT,
                            Uwagi TEXT NOT NULL,
                            FOREIGN KEY (Id_Pozycji) REFERENCES Pozycje(Id) ON DELETE CASCADE
                        );
                    ";
                    polecenie.ExecuteNonQuery();
                }

                Dodaj_Dane_Startowe_Jesli_Pusta(polaczenie);
            }
        }

        // Wypełnia pustą bazę kilkoma przykładowymi rekordami na start
        private void Dodaj_Dane_Startowe_Jesli_Pusta(SqliteConnection polaczenie)
        {
            long liczba_pozycji = 0;

            using (SqliteCommand sprawdz = polaczenie.CreateCommand())
            {
                sprawdz.CommandText = "SELECT COUNT(*) FROM Pozycje;";
                object? wynik = sprawdz.ExecuteScalar();
                if (wynik != null)
                {
                    liczba_pozycji = Convert.ToInt64(wynik);
                }
            }

            if (liczba_pozycji > 0)
            {
                return;
            }

            string teraz = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            using (SqliteCommand wstaw = polaczenie.CreateCommand())
            {
                wstaw.CommandText = @"
                    INSERT INTO Pozycje (Typ, Tytul, Rok_Wydania, Gatunek, Nosnik, Data_Dodania, Rezyser, Czas_Trwania_Minuty)
                    VALUES ('Film', 'Incepcja', 2010, 'Sci-Fi', 'Fizyczny', $data, 'Christopher Nolan', 148);

                    INSERT INTO Pozycje (Typ, Tytul, Rok_Wydania, Gatunek, Nosnik, Data_Dodania, Wykonawca, Liczba_Utworow)
                    VALUES ('Muzyka', 'Random Access Memories', 2013, 'Elektronika', 'Fizyczny', $data, 'Daft Punk', 13);

                    INSERT INTO Pozycje (Typ, Tytul, Rok_Wydania, Gatunek, Nosnik, Data_Dodania, Platforma, Wiek_Pegi)
                    VALUES ('Gra', 'Wiedźmin 3: Dziki Gon', 2015, 'RPG', 'Cyfrowy', $data, 'PC', 18);

                    INSERT INTO Recenzje (Id_Pozycji, Autor, Ocena, Tresc, Data_Dodania)
                    VALUES (1, 'Jan', 9, 'Świetny scenariusz i muzyka.', $data);

                    INSERT INTO Recenzje (Id_Pozycji, Autor, Ocena, Tresc, Data_Dodania)
                    VALUES (3, 'Anna', 10, 'Jedna z najlepszych gier RPG.', $data);

                    INSERT INTO Wypozyczenia (Id_Pozycji, Osoba, Data_Wypozyczenia, Data_Zwrotu, Uwagi)
                    VALUES (1, 'Marek Kowalski', $data, NULL, 'Pożyczone na weekend');
                ";
                wstaw.Parameters.AddWithValue("$data", teraz);
                wstaw.ExecuteNonQuery();
            }
        }
    }
}