using System.Collections.Generic;

class Classe
{
    private string _nom;
    private List<Etudiant> _etudiants;

    public Classe(string nom)
    {
        _nom = nom;
        _etudiants = new List<Etudiant>();
    }

    public string Nom => _nom;

    public void AjouterEtudiant(Etudiant e)
    {
        throw new NotImplementedException();
    }
}