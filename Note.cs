class Note
{
    private double _valeur;

    public Note(double valeur)
    {
        _valeur = valeur;
    }

    public double Valeur => _valeur;

    public void CalculerMoyenne()
    {
        throw new NotImplementedException();
    }
}