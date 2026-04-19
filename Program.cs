using System;



class Program
{
    static void Main(string[] args)
    {
        Etudiant e = new Etudiant("Dupont", "Jean", 20, "E001");
        Professeur p = new Professeur("Martin", "Paul", 45, "Math");

        Console.WriteLine("Squelette opérationnel.");
    }
}