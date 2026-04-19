using System.Collections.Generic;

class Ecole
{
    private string _nom;
    private List<Classe> _classes;

    public Ecole(string nom)
    {
        _nom = nom;
        _classes = new List<Classe>();
    }

    public string Nom => _nom;

    public void AjouterClasse(Classe c)
    {
        throw new NotImplementedException();
    }
}