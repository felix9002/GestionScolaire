class Etudiant : Personne
{
    private string _matricule;

    public Etudiant(string nom, string prenom, int age, string matricule)
        : base(nom, prenom, age)
    {
        _matricule = matricule;
    }

    public string Matricule => _matricule;

    public override void SePresenter()
    {
        throw new NotImplementedException();
    }

    public void Etudier()
    {
        throw new NotImplementedException();
    }
}