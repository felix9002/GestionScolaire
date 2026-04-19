class Cours
{
    private string _nom;
    private string _code;
    private List<Etudiant> _etudiants;

    public Cours(string nom, string code)
    {
        _nom = nom;
        _code = code;
        _etudiants = new List<Etudiant>();
    }

    public string Nom => _nom;

    public void AjouterEtudiant(Etudiant e)
    {
        throw new NotImplementedException();
    }
}