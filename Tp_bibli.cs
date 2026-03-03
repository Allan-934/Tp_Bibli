using System;
using System.Collections.Generic;

// Partie 1 : La structure du livre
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
        // Partie 1 : Création des livres
        Livre l1 = new Livre { Titre = "Le Petit Prince", Auteur = "A. de Saint-Exupéry", Annee = 1943, Pages = 96, EstDisponible = true };
        Livre l2 = new Livre { Titre = "1984", Auteur = "George Orwell", Annee = 1949, Pages = 328, EstDisponible = false };
        Livre l3 = new Livre { Titre = "Le Silence des Agneaux", Auteur = "Thomas Harris", Annee = 1988, Pages = 350, EstDisponible = true };

        // Partie 2 : Création de la liste et ajout
        List<Livre> bibliotheque = new List<Livre>();
        bibliotheque.Add(l1);
        bibliotheque.Add(l2);
        bibliotheque.Add(l3);

        // Partie 2: Affichage de tous les livres + foreach 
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

        // Partie 4 : Calculs 
        int totalPages = 0;
        int nbDisponibles = 0;

        foreach (Livre livre in bibliotheque)
        {
            totalPages += livre.Pages;
            if (livre.EstDisponible) nbDisponibles++;
        }

        Console.WriteLine("\n--- Statistiques ---");
        Console.WriteLine($"Nombre total de pages : {totalPages}");
        Console.WriteLine($"Nombre de livres disponibles : {nbDisponibles}");

        // Partie 5 : Recherche 
        Console.WriteLine("\nQuel titre recherchez-vous ?");
        string saisieRecherche = Console.ReadLine();
        bool trouve = false;

        foreach (Livre livre in bibliotheque)
        {
            if (livre.Titre.Equals(saisieRecherche, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Trouvé : {livre.Titre} par {livre.Auteur} ({livre.Annee}) - Dispo : {livre.EstDisponible}");
                trouve = true;
                break; 
            }
        }
        if (!trouve) Console.WriteLine("Livre introuvable.");

        //  Partie 6 : Emprunt (Modification) 
        Console.WriteLine("\nQuel livre voulez-vous emprunter ?");
        string titreEmprunt = Console.ReadLine();
        bool empruntReussi = false;

        for (int i = 0; i < bibliotheque.Count; i++)
        {
            // On vérifie le titre et la disponibilité
            if (bibliotheque[i].Titre.Equals(titreEmprunt, StringComparison.OrdinalIgnoreCase) && bibliotheque[i].EstDisponible)
            {
                // Comme c'est une struct, on doit copier, modifier, puis réassigner
                Livre livreModifie = bibliotheque[i];
                livreModifie.EstDisponible = false;
                bibliotheque[i] = livreModifie;

                empruntReussi = true;
                break;
            }
        }

        if (empruntReussi) Console.WriteLine("Emprunt validé !");
        else Console.WriteLine("Emprunt impossible (livre inexistant ou déjà pris).");

        bool continuer = true;

        while (continuer)
        {
            Console.WriteLine("\n=== MENU BIBLIOTHÈQUE ===");
            Console.WriteLine("1. Afficher tous les livres");
            Console.WriteLine("2. Afficher les livres disponibles");
            Console.WriteLine("3. Rechercher un livre");
            Console.WriteLine("4. Emprunter un livre");
            Console.WriteLine("5. Ajouter un livre (Saisie clavier)");
            Console.WriteLine("6. Quitter");
            Console.Write("Votre choix : ");

            string choix = Console.ReadLine();

            switch (choix)
            {
                case "1":
                    Console.WriteLine("\n--- Inventaire complet ---");
                    foreach (Livre livre in bibliotheque)
                    {
                        Console.WriteLine($"{livre.Titre} | {livre.Auteur} ({livre.Annee})");
                    }
                    break;

                case "2":
                    Console.WriteLine("\n--- Livres disponibles ---");
                    foreach (Livre livre in bibliotheque)
                    {
                        if (livre.EstDisponible) Console.WriteLine($"- {livre.Titre}");
                    }
                    break;

                case "3":
                    Console.WriteLine("\nQuel titre recherchez-vous ?");
                    string saisieRecherche = Console.ReadLine();
                    bool trouve = false;
                    foreach (Livre livre in bibliotheque)
                    {
                        if (livre.Titre.Equals(saisieRecherche, StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine($"Trouvé : {livre.Titre} par {livre.Auteur} ({livre.Annee}) - Dispo : {livre.EstDisponible}");
                            trouve = true;
                            break;
                        }
                    }
                    if (!trouve) Console.WriteLine("Livre introuvable.");
                    break;

                case "4":
                    Console.WriteLine("\nQuel livre voulez-vous emprunter ?");
                    string titreEmprunt = Console.ReadLine();
                    bool empruntReussi = false;
                    for (int i = 0; i < bibliotheque.Count; i++)
                    {
                        if (bibliotheque[i].Titre.Equals(titreEmprunt, StringComparison.OrdinalIgnoreCase) && bibliotheque[i].EstDisponible)
                        {
                            Livre livreModifie = bibliotheque[i];
                            livreModifie.EstDisponible = false;
                            bibliotheque[i] = livreModifie;
                            empruntReussi = true;
                            break;
                        }
                    }
                    Console.WriteLine(empruntReussi ? "Emprunt validé !" : "Emprunt impossible.");
                    break;

                case "5":
                    // Partie 7: Ajout via saisie clavier
                    Livre nvx;
                    Console.Write("Titre : "); nvx.Titre = Console.ReadLine();
                    Console.Write("Auteur : "); nvx.Auteur = Console.ReadLine();
                    Console.Write("Année : "); nvx.Annee = int.Parse(Console.ReadLine());
                    Console.Write("Nombre de pages : "); nvx.Pages = int.Parse(Console.ReadLine());
                    nvx.EstDisponible = true; // Par défaut disponible
                    
                    bibliotheque.Add(nvx);
                    Console.WriteLine("Livre ajouté avec succès !");
                    break;

                case "6":
                    continuer = false;
                    Console.WriteLine("Fermeture du programme...");
                    break;

                default:
                    Console.WriteLine("Option invalide, réessayez.");
                    break;
            }
        }
    }
}
    
