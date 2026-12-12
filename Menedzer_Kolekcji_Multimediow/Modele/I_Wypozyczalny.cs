namespace Menedzer_Kolekcji_Multimediow.Modele
{
    // Interfejs dla obiektów, które mogą być wypożyczane znajomym
    public interface I_Wypozyczalny
    {
        bool Czy_Wypozyczony { get; }
        string Wypozyczony_Komu { get; }
        string Status_Wypozyczenia { get; }
        void Ustaw_Wypozyczenie(string wypozyczony_komu);
    }
}