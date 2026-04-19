class Bulletin
{
    private double _moyenne;

    public Bulletin(double moyenne)
    {
        _moyenne = moyenne;
    }

    public double Moyenne => _moyenne;

    public void Generer()
    {
        throw new NotImplementedException();
    }
}