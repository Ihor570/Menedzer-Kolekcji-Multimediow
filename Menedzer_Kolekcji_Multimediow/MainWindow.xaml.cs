using Menedzer_Kolekcji_Multimediow.Modele;
using Menedzer_Kolekcji_Multimediow.Uslugi;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Menedzer_Kolekcji_Multimediow
{
    // Główne okno aplikacji WPF
    public partial class MainWindow : Window
    {
        private readonly Menedzer_Kolekcji _Menedzer;
        private int? _Edytowane_Id;
        private bool _Czy_Zainicjalizowano;

        public MainWindow()
        {
            InitializeComponent();
            _Menedzer = new Menedzer_Kolekcji();
            _Czy_Zainicjalizowano = true;

            Aktualizuj_Etykiety_Formularza();
            Odswiez_Wszystko();
        }

        // Odświeża tabele, listy rozwijane i pasek statystyk
        private void Odswiez_Wszystko()
        {
            if (!_Czy_Zainicjalizowano)
            {
                return;
            }

            Odswiez_Tabele_Pozycji();
            Odswiez_Listy_Pozycji();
            Odswiez_Tabele_Recenzji();
            Odswiez_Tabele_Wypozyczen();
            Tekst_Statystyki.Text = _Menedzer.Pobierz_Statystyki_Tekst();
        }

        private void Odswiez_Tabele_Pozycji()
        {
            string szukaj = Pole_Szukaj.Text;
            string filtr_typu = Pobierz_Tekst_Combo(Combo_Filtr_Typu, "Wszystkie");
            string filtr_nosnika = Pobierz_Tekst_Combo(Combo_Filtr_Nosnika, "Wszystkie");
            string sortowanie = Pobierz_Tekst_Combo(Combo_Sortowanie, "Najnowsze");
            bool tylko_wypozyczone = Check_Tylko_Wypozyczone.IsChecked == true;

            List<Pozycja_Multimedialna> pozycje = _Menedzer.Pobierz_Pozycje(
                szukaj,
                filtr_typu,
                filtr_nosnika,
                tylko_wypozyczone,
                sortowanie);

            Tabela_Pozycji.ItemsSource = pozycje;
        }

        private void Odswiez_Listy_Pozycji()
        {
            int? wybrana_recenzja_id = (Combo_Pozycja_Recenzja.SelectedItem as Pozycja_Multimedialna)?.Id;
            int? wybrane_wypozyczenie_id = (Combo_Pozycja_Wypozyczenie.SelectedItem as Pozycja_Multimedialna)?.Id;

            List<Pozycja_Multimedialna> wszystkie = _Menedzer.Pobierz_Pozycje();

            Combo_Pozycja_Recenzja.ItemsSource = wszystkie;
            Combo_Pozycja_Wypozyczenie.ItemsSource = wszystkie;

            Ustaw_Wybrana_Pozycje_W_Combo(Combo_Pozycja_Recenzja, wszystkie, wybrana_recenzja_id);
            Ustaw_Wybrana_Pozycje_W_Combo(Combo_Pozycja_Wypozyczenie, wszystkie, wybrane_wypozyczenie_id);
        }

        private void Ustaw_Wybrana_Pozycje_W_Combo(ComboBox combo, List<Pozycja_Multimedialna> lista, int? id_do_wyboru)
        {
            if (lista.Count == 0)
            {
                combo.SelectedIndex = -1;
                return;
            }

            if (id_do_wyboru.HasValue)
            {
                foreach (Pozycja_Multimedialna p in lista)
                {
                    if (p.Id == id_do_wyboru.Value)
                    {
                        combo.SelectedItem = p;
                        return;
                    }
                }
            }

            combo.SelectedIndex = 0;
        }

        private void Odswiez_Tabele_Recenzji()
        {
            Tabela_Recenzji.ItemsSource = _Menedzer.Pobierz_Recenzje();
        }

        private void Odswiez_Tabele_Wypozyczen()
        {
            bool tylko_aktywne = Check_Tylko_Aktywne_Wypozyczenia.IsChecked == true;
            Tabela_Wypozyczen.ItemsSource = _Menedzer.Pobierz_Wypozyczenia(null, tylko_aktywne);
        }

        private string Pobierz_Tekst_Combo(ComboBox combo, string domyslna)
        {
            if (combo.SelectedItem is ComboBoxItem element && element.Content != null)
            {
                return element.Content.ToString() ?? domyslna;
            }
            return domyslna;
        }

        // Zmienia etykiety pól specyficznych w zależności od wybranego typu (Film / Muzyka / Gra)
        private void Aktualizuj_Etykiety_Formularza()
        {
            string typ = Pobierz_Tekst_Combo(Combo_Typ, "Film");

            if (typ == "Film")
            {
                Etykieta_Pole_1.Text = "Reżyser:";
                Etykieta_Pole_2.Text = "Czas trwania (min):";
            }
            else if (typ == "Muzyka")
            {
                Etykieta_Pole_1.Text = "Wykonawca:";
                Etykieta_Pole_2.Text = "Liczba utworów:";
            }
            else
            {
                Etykieta_Pole_1.Text = "Platforma (np. PC, PS5):";
                Etykieta_Pole_2.Text = "Ograniczenie PEGI (3–18):";
            }
        }

        // Buduje obiekt Film, Muzyka lub Gra na podstawie danych z formularza
        private Pozycja_Multimedialna Zbuduj_Pozycje_Z_Formularza(int id = 0)
        {
            string typ = Pobierz_Tekst_Combo(Combo_Typ, "Film");
            string tytul = Pole_Tytul.Text;
            string gatunek = Pole_Gatunek.Text;
            string pole_1 = Pole_Dodatkowe_1.Text;

            if (!uint.TryParse(Pole_Rok.Text.Trim(), out uint rok_wydania))
            {
                throw new ArgumentException("Podaj poprawny rok wydania (liczba całkowita).");
            }

            if (!uint.TryParse(Pole_Dodatkowe_2.Text.Trim(), out uint wartosc_liczba))
            {
                throw new ArgumentException($"Pole \"{Etykieta_Pole_2.Text}\" musi zawierać poprawną liczbę.");
            }

            string nosnik_tekst = Pobierz_Tekst_Combo(Combo_Nosnik, "Fizyczny");
            Rodzaj_Nosnika nosnik = nosnik_tekst == "Cyfrowy"
                ? Rodzaj_Nosnika.Cyfrowy
                : Rodzaj_Nosnika.Fizyczny;

            if (typ == "Film")
            {
                return new Film(tytul, rok_wydania, gatunek, nosnik, pole_1, wartosc_liczba, id);
            }
            else if (typ == "Muzyka")
            {
                return new Muzyka(tytul, rok_wydania, gatunek, nosnik, pole_1, wartosc_liczba, id);
            }
            else
            {
                return new Gra(tytul, rok_wydania, gatunek, nosnik, pole_1, wartosc_liczba, id);
            }
        }

        private void Wyczysc_Formularz_Pozycji()
        {
            _Edytowane_Id = null;
            Tekst_Tryb_Formularza.Text = "Tryb: Dodawanie nowej pozycji";
            Pole_Tytul.Text = string.Empty;
            Pole_Rok.Text = string.Empty;
            Pole_Gatunek.Text = string.Empty;
            Pole_Dodatkowe_1.Text = string.Empty;
            Pole_Dodatkowe_2.Text = string.Empty;
            Combo_Nosnik.SelectedIndex = 0;
            Tabela_Pozycji.SelectedItem = null;
            Pole_Opis_Szczegolowy.Text = "Kliknij pozycję w tabeli, aby zobaczyć jej szczegółowy opis.";
        }

        // Obsługa zakładki Kolekcja

        private void Filtr_Zmieniony(object sender, RoutedEventArgs e)
        {
            if (!_Czy_Zainicjalizowano)
            {
                return;
            }
            Odswiez_Tabele_Pozycji();
        }

        private void Przycisk_Wyczysc_Filtry_Click(object sender, RoutedEventArgs e)
        {
            _Czy_Zainicjalizowano = false;
            Pole_Szukaj.Text = string.Empty;
            Combo_Filtr_Typu.SelectedIndex = 0;
            Combo_Filtr_Nosnika.SelectedIndex = 0;
            Combo_Sortowanie.SelectedIndex = 0;
            Check_Tylko_Wypozyczone.IsChecked = false;
            _Czy_Zainicjalizowano = true;

            Odswiez_Tabele_Pozycji();
        }

        private void Combo_Typ_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_Czy_Zainicjalizowano)
            {
                return;
            }
            Aktualizuj_Etykiety_Formularza();
        }

        private void Tabela_Pozycji_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Tabela_Pozycji.SelectedItem is not Pozycja_Multimedialna wybrana)
            {
                return;
            }

            // Pobranie szczegółowego opisu dla wybranej pozycji
            Pole_Opis_Szczegolowy.Text = wybrana.Pobierz_Opis_Szczegolowy();

            _Edytowane_Id = wybrana.Id;
            Tekst_Tryb_Formularza.Text = $"Tryb: Edycja pozycji ID {wybrana.Id}";

            Pole_Tytul.Text = wybrana.Tytul;
            Pole_Rok.Text = wybrana.Rok_Wydania.ToString();
            Pole_Gatunek.Text = wybrana.Gatunek;
            Combo_Nosnik.SelectedIndex = wybrana.Nosnik == Rodzaj_Nosnika.Cyfrowy ? 1 : 0;

            if (wybrana is Film film)
            {
                Combo_Typ.SelectedIndex = 0;
                Pole_Dodatkowe_1.Text = film.Rezyser;
                Pole_Dodatkowe_2.Text = film.Czas_Trwania_Minuty.ToString();
            }
            else if (wybrana is Muzyka muzyka)
            {
                Combo_Typ.SelectedIndex = 1;
                Pole_Dodatkowe_1.Text = muzyka.Wykonawca;
                Pole_Dodatkowe_2.Text = muzyka.Liczba_Utworow.ToString();
            }
            else if (wybrana is Gra gra)
            {
                Combo_Typ.SelectedIndex = 2;
                Pole_Dodatkowe_1.Text = gra.Platforma;
                Pole_Dodatkowe_2.Text = gra.Wiek_Pegi.ToString();
            }
        }

        private void Przycisk_Dodaj_Pozycje_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Pozycja_Multimedialna nowa_pozycja = Zbuduj_Pozycje_Z_Formularza();
                _Menedzer.Dodaj_Pozycje(nowa_pozycja);
                Wyczysc_Formularz_Pozycji();
                Odswiez_Wszystko();
                MessageBox.Show("Pozycja została dodana do kolekcji.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd danych", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Przycisk_Zapisz_Zmiany_Click(object sender, RoutedEventArgs e)
        {
            if (!_Edytowane_Id.HasValue)
            {
                MessageBox.Show("Najpierw wybierz pozycję z tabeli, którą chcesz edytować.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                Pozycja_Multimedialna zaktualizowana = Zbuduj_Pozycje_Z_Formularza(_Edytowane_Id.Value);
                _Menedzer.Aktualizuj_Pozycje(zaktualizowana);
                Wyczysc_Formularz_Pozycji();
                Odswiez_Wszystko();
                MessageBox.Show("Zmiany zostały zapisane.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd danych", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Przycisk_Wyczysc_Formularz_Click(object sender, RoutedEventArgs e)
        {
            Wyczysc_Formularz_Pozycji();
        }

        private void Przycisk_Usun_Pozycje_Click(object sender, RoutedEventArgs e)
        {
            if (Tabela_Pozycji.SelectedItem is not Pozycja_Multimedialna wybrana)
            {
                MessageBox.Show("Wybierz pozycję z tabeli do usunięcia.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            MessageBoxResult decyzja = MessageBox.Show(
                $"Czy na pewno usunąć \"{wybrana.Tytul}\" wraz z jej recenzjami i historią wypożyczeń?",
                "Potwierdzenie usunięcia",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (decyzja == MessageBoxResult.Yes)
            {
                _Menedzer.Usun_Pozycje(wybrana.Id);
                Wyczysc_Formularz_Pozycji();
                Odswiez_Wszystko();
            }
        }

        // Obsługa zakładki Recenzje

        private void Przycisk_Dodaj_Recenzje_Click(object sender, RoutedEventArgs e)
        {
            if (Combo_Pozycja_Recenzja.SelectedItem is not Pozycja_Multimedialna wybrana)
            {
                MessageBox.Show("Wybierz pozycję, którą chcesz ocenić.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                uint ocena = uint.Parse(Pobierz_Tekst_Combo(Combo_Ocena, "8"));
                _Menedzer.Dodaj_Recenzje(wybrana.Id, Pole_Autor_Recenzji.Text, ocena, Pole_Tresc_Recenzji.Text);

                Pole_Autor_Recenzji.Text = string.Empty;
                Pole_Tresc_Recenzji.Text = string.Empty;
                Odswiez_Wszystko();
                MessageBox.Show("Recenzja została dodana.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd danych", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Przycisk_Usun_Recenzje_Click(object sender, RoutedEventArgs e)
        {
            if (Tabela_Recenzji.SelectedItem is not Recenzja wybrana)
            {
                MessageBox.Show("Zaznacz recenzję w tabeli, aby ją usunąć.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _Menedzer.Usun_Recenzje(wybrana.Id);
            Odswiez_Wszystko();
        }

        // Obsługa zakładki Wypożyczenia

        private void Filtr_Wypozyczen_Zmieniony(object sender, RoutedEventArgs e)
        {
            if (!_Czy_Zainicjalizowano)
            {
                return;
            }
            Odswiez_Tabele_Wypozyczen();
        }

        private void Przycisk_Wypozycz_Click(object sender, RoutedEventArgs e)
        {
            if (Combo_Pozycja_Wypozyczenie.SelectedItem is not Pozycja_Multimedialna wybrana)
            {
                MessageBox.Show("Wybierz pozycję do wypożyczenia.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                _Menedzer.Wypozycz_Pozycje(wybrana.Id, Pole_Osoba_Wypozyczenie.Text, Pole_Uwagi_Wypozyczenie.Text);

                Pole_Osoba_Wypozyczenie.Text = string.Empty;
                Pole_Uwagi_Wypozyczenie.Text = string.Empty;
                Odswiez_Wszystko();
                MessageBox.Show("Wypożyczenie zostało zapisane.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nie można wypożyczyć", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Przycisk_Oznacz_Zwrot_Click(object sender, RoutedEventArgs e)
        {
            if (Tabela_Wypozyczen.SelectedItem is not Wypozyczenie wybrane)
            {
                MessageBox.Show("Zaznacz wypożyczenie w tabeli.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (wybrane.Czy_Zwrocono)
            {
                MessageBox.Show("Ta pozycja została już wcześniej zwrócona.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _Menedzer.Oznacz_Zwrot(wybrane.Id);
            Odswiez_Wszystko();
        }

        private void Przycisk_Usun_Wypozyczenie_Click(object sender, RoutedEventArgs e)
        {
            if (Tabela_Wypozyczen.SelectedItem is not Wypozyczenie wybrane)
            {
                MessageBox.Show("Zaznacz wpis w tabeli, aby go usunąć.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _Menedzer.Usun_Wypozyczenie(wybrane.Id);
            Odswiez_Wszystko();
        }

        // Obsługa górnego paska

        private void Przycisk_Eksport_Csv_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog okno = new SaveFileDialog
            {
                Title = "Eksportuj kolekcję do CSV",
                Filter = "Pliki CSV (*.csv)|*.csv",
                FileName = "kolekcja_multimediow.csv"
            };

            if (okno.ShowDialog() == true)
            {
                try
                {
                    List<Pozycja_Multimedialna> pozycje = _Menedzer.Pobierz_Pozycje(
                        Pole_Szukaj.Text,
                        Pobierz_Tekst_Combo(Combo_Filtr_Typu, "Wszystkie"),
                        Pobierz_Tekst_Combo(Combo_Filtr_Nosnika, "Wszystkie"),
                        Check_Tylko_Wypozyczone.IsChecked == true,
                        Pobierz_Tekst_Combo(Combo_Sortowanie, "Najnowsze"));

                    _Menedzer.Eksportuj_Do_Csv(okno.FileName, pozycje);
                    MessageBox.Show("Plik CSV został zapisany.", "Eksport zakończony", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Błąd podczas zapisu pliku: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}