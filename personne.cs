using System;

abstract class Personne
{
    private string _nom;
    private string _prenom;
    private int _age;

    public Personne(string nom, string prenom, int age)
    {
        _nom = nom;
        _prenom = prenom;
        _age = age;
    }

    public string Nom => _nom;
    public string Prenom => _prenom;
    public int Age => _age;

    public virtual void SePresenter()
    {
        throw new NotImplementedException();
    }
}