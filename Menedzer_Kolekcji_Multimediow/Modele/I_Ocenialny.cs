namespace Menedzer_Kolekcji_Multimediow.Modele
{
    // Interfejs dla obiektów, które mogą posiadać oceny i recenzje
    public interface I_Ocenialny
    {
        double Srednia_Ocena { get; }
        int Liczba_Recenzji { get; }
        string Tekst_Oceny { get; }
        void Ustaw_Podsumowanie_Ocen(double srednia_ocena, int liczba_recenzji);
    }
}