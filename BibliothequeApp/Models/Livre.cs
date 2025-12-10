using System;

namespace BibliothequeApp.Models
{
    public class Livre : Document
    {
        public int NombrePages { get; set; }

        public Livre(string titre, string auteur, int annee, int nombrePages)
            : base(titre, auteur, annee)
        {
            NombrePages = nombrePages;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"[LIVRE] {Titre} - {Auteur} ({Annee}) | Pages: {NombrePages} | ID: {Id}");
        }
    }
}
