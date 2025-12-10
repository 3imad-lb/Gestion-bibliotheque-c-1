using System;
using System.Collections.Generic;
using System.IO;
using BibliothequeApp.Models;
using BibliothequeApp.Exceptions;

namespace BibliothequeApp
{
    public class Bibliotheque
    {
        private List<Document> documents = new();

        public void AjouterDocument(Document d)
        {
            documents.Add(d);
            Console.WriteLine("✔ Document ajouté avec succès !");
        }

        public void SupprimerDocument(Guid id)
        {
            Document doc = documents.Find(d => d.Id == id);

            if (doc == null)
                throw new DocumentNonTrouveException("Document introuvable !");

            documents.Remove(doc);
            Console.WriteLine("✔ Suppression réussie !");
        }

        public void AfficherTous()
        {
            if (documents.Count == 0)
            {
                Console.WriteLine("Aucun document dans la bibliothèque.");
                return;
            }

            foreach (var d in documents)
                d.AfficherDetails();
        }

        public List<Document> Rechercher(string motCle)
        {
            var result = documents.FindAll(d =>
                d.Titre.Contains(motCle, StringComparison.OrdinalIgnoreCase) ||
                d.Auteur.Contains(motCle, StringComparison.OrdinalIgnoreCase));

            if (result.Count == 0)
                throw new DocumentNonTrouveException("Aucun document correspondant.");

            return result;
        }

        
        
        public void Sauvegarder(string chemin)
        {
            using FileStream fs = new FileStream(chemin, FileMode.Create);
            using StreamWriter sw = new StreamWriter(fs);

            foreach (var d in documents)
            {
                if (d is Livre livre)
                    sw.WriteLine($"Livre;{livre.Id};{livre.Titre};{livre.Auteur};{livre.Annee};{livre.NombrePages}");

                else if (d is Magazine mag)
                    sw.WriteLine($"Magazine;{mag.Id};{mag.Titre};{mag.Auteur};{mag.Annee};{mag.Numero}");

                else if (d is DocumentPDF pdf)
                    sw.WriteLine($"PDF;{pdf.Id};{pdf.Titre};{pdf.Auteur};{pdf.Annee};{pdf.TailleEnMo}");
            }

            Console.WriteLine("Sauvegarde réussie !");
        }

        
        
        public void Charger(string chemin)
        {
            if (!File.Exists(chemin))
                throw new FileNotFoundException("Fichier introuvable.");

            documents.Clear();

            foreach (var line in File.ReadLines(chemin))
            {
                string[] data = line.Split(';');

                if (data.Length != 6)
                    throw new FormatException("Format CSV incorrect.");

                string type = data[0];
                string titre = data[2];
                string auteur = data[3];
                int annee = int.Parse(data[4]);

                switch (type)
                {
                    case "Livre":
                        documents.Add(new Livre(titre, auteur, annee, int.Parse(data[5])));
                        break;

                    case "Magazine":
                        documents.Add(new Magazine(titre, auteur, annee, int.Parse(data[5])));
                        break;

                    case "PDF":
                        documents.Add(new DocumentPDF(titre, auteur, annee, double.Parse(data[5])));
                        break;

                    default:
                        throw new FormatException("Type inconnu dans le fichier.");
                }
            }

            Console.WriteLine("Chargement terminé !");
        }
    }
}
