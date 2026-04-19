class Professeur : Personne
{
    private string _specialite;

    public Professeur(string nom, string prenom, int age, string specialite)
        : base(nom, prenom, age)
    {
        _specialite = specialite;
    }

    public string Specialite => _specialite;

    public override void SePresenter()
    {
        throw new NotImplementedException();
    }

    public void Enseigner()
    {
        throw new NotImplementedException();
    }
}