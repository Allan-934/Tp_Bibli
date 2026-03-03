using System;
using System.Collections.Generic;

// Partie 1.1 : La structure simple
public struct Livre
{
    public string Titre;
    public string Auteur;
    public int Annee;
    public int Pages;
    public bool EstDisponible;
}

class Program
{
    static void Main()
    {
        // Partie 1.2 : Création et initialisation manuelle
        Livre l1 = new Livre { Titre = "Le Petit Prince", Auteur = "A. de Saint-Exupéry", Annee = 1943, Pages = 96, EstDisponible = true };
        Livre l2 = new Livre { Titre = "1984", Auteur = "George Orwell", Annee = 1949, Pages = 328, EstDisponible = false };
        Livre l3 = new Livre { Titre = "Le Silence des Agneaux", Auteur = "Thomas Harris", Annee = 1988, Pages = 350, EstDisponible = true };

        // Partie 2 : Création de la liste et ajout
        List<Livre> bibliotheque = new List<Livre>();
        bibliotheque.Add(l1);
        bibliotheque.Add(l2);
        bibliotheque.Add(l3);

        // Partie 2.3 : Affichage de tous les livres
        Console.WriteLine("--- Inventaire complet ---");
        foreach (Livre livre in bibliotheque)
        {
            Console.WriteLine($"{livre.Titre} | {livre.Auteur} ({livre.Annee})");
        }

        // Partie 3 : Filtrages
        Console.WriteLine("\n--- Livres disponibles ---");
        foreach (Livre livre in bibliotheque)
        {
            if (livre.EstDisponible) Console.WriteLine($"- {livre.Titre}");
        }

        Console.WriteLine("\n--- Livres > 300 pages ---");
        foreach (Livre livre in bibliotheque)
        {
            if (livre.Pages > 300) Console.WriteLine($"- {livre.Titre} ({livre.Pages} p.)");
        }

        Console.WriteLine("\n--- Livres après l'an 2000 ---");
        foreach (Livre livre in bibliotheque)
        {
            if (livre.Annee > 2000) Console.WriteLine($"- {livre.Titre}");
        }
    }
}