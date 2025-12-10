﻿using System;
using BibliothequeApp;
using BibliothequeApp.Models;
using BibliothequeApp.Exceptions;

class Program
{
    static void Main()
    {
        Bibliotheque biblio = new Bibliotheque();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== MENU BIBLIOTHÈQUE =====");
            Console.WriteLine("1. Ajouter un document");
            Console.WriteLine("2. Afficher tous les documents");
            Console.WriteLine("3. Rechercher un document");
            Console.WriteLine("4. Supprimer un document");
            Console.WriteLine("5. Sauvegarder");
            Console.WriteLine("6. Charger");
            Console.WriteLine("7. Quitter");
            Console.Write("Choix : ");

            string choix = Console.ReadLine();

            try
            {
                switch (choix)
                {
                    case "1":
                        Ajouter(biblio);
                        break;

                    case "2":
                        biblio.AfficherTous();
                        break;

                    case "3":
                        Console.Write("Mot clé : ");
                        string mot = Console.ReadLine();
                        var results = biblio.Rechercher(mot);
                        foreach (var r in results) r.AfficherDetails();
                        break;

                    case "4":
                        Console.Write("ID du document : ");
                        Guid id = Guid.Parse(Console.ReadLine());
                        biblio.SupprimerDocument(id);
                        break;

                    case "5":
                        biblio.Sauvegarder("bibliotheque.txt");
                        break;

                    case "6":
                        biblio.Charger("bibliotheque.txt");
                        break;

                    case "7":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Choix invalide.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }
    }

    static void Ajouter(Bibliotheque b)
    {
        Console.WriteLine("\n1. Livre\n2. Magazine\n3. PDF");
        Console.Write("Type : ");
        string type = Console.ReadLine();

        Console.Write("Titre : ");
        string titre = Console.ReadLine();
        Console.Write("Auteur : ");
        string auteur = Console.ReadLine();
        Console.Write("Année : ");
        int annee = int.Parse(Console.ReadLine());

        switch (type)
        {
            case "1":
                Console.Write("Nombre de pages : ");
                int pages = int.Parse(Console.ReadLine());
                b.AjouterDocument(new Livre(titre, auteur, annee, pages));
                break;

            case "2":
                Console.Write("Numéro du magazine : ");
                int numero = int.Parse(Console.ReadLine());
                b.AjouterDocument(new Magazine(titre, auteur, annee, numero));
                break;

            case "3":
                Console.Write("Taille en Mo : ");
                double taille = double.Parse(Console.ReadLine());
                b.AjouterDocument(new DocumentPDF(titre, auteur, annee, taille));
                break;

            default:
                Console.WriteLine("Type invalide.");
                break;
        }
    }
}
