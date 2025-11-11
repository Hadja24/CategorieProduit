using System;
using ProduitApp.Controller;
using ProduitApp.Entity;
using ProduitApp.Service;

namespace ProduitApp.View
{
    public class MenuView
    {
        private readonly CategorieService categorieService = new();
        private readonly ProduitService produitService = new();

        private readonly CategorieController categorieController;
        private readonly ProduitController produitController;

        public MenuView()
        {
            categorieController = new CategorieController(categorieService);
            produitController = new ProduitController(produitService);
        }

        public void AfficherMenu()
        {
            int choix;
            do
            {
                Console.WriteLine("\n===== MENU PRODUIT =====");
                Console.WriteLine("1. Ajouter Catégorie");
                Console.WriteLine("2. Lister Catégories");
                Console.WriteLine("3. Ajouter Produit");
                Console.WriteLine("4. Lister Produits");
                Console.WriteLine("5. Lister Produits par Catégorie");
                Console.WriteLine("6. Produit le plus cher");
                Console.WriteLine("0. Quitter");
                Console.Write("Votre choix : ");
                choix = int.Parse(Console.ReadLine() ?? "0");

                switch (choix)
                {
                    case 1: AjouterCategorie(); break;
                    case 2: ListerCategorie(); break;
                    case 3: AjouterProduit(); break;
                    case 4: ListerProduits(); break;
                    case 5: ListerProduitsParCategorie(); break;
                    case 6: ProduitLePlusCher(); break;
                }

            } while (choix != 0);
        }

        private void AjouterCategorie()
        {
            Console.Write("ID Catégorie : ");
            int id = int.Parse(Console.ReadLine()!);
            Console.Write("Libellé : ");
            string libelle = Console.ReadLine()!;
            Console.WriteLine(categorieController.AjouterCategorie(id, libelle));
        }

        private void ListerCategorie()
        {
            foreach (var c in categorieController.GetAll())
                Console.WriteLine(c);
        }

        private void AjouterProduit()
        {
            Console.Write("ID Produit : ");
            int id = int.Parse(Console.ReadLine()!);
            Console.Write("Libellé : ");
            string libelle = Console.ReadLine()!;
            Console.Write("Prix : ");
            double prix = double.Parse(Console.ReadLine()!);
            Console.Write("Quantité en stock : ");
            int qte = int.Parse(Console.ReadLine()!);

            Console.WriteLine("=== Choisissez une catégorie ===");
            foreach (var c in categorieController.GetAll())
                Console.WriteLine(c);

            Console.Write("ID catégorie : ");
            int idCat = int.Parse(Console.ReadLine()!);
            var categorie = categorieController.GetById(idCat);
            if(categorie == null)
            {
                Console.WriteLine("Catégorie non trouvée !");
                return;
            }

            Console.WriteLine(produitController.AjouterProduit(id, libelle, prix, qte, categorie));
        }

        private void ListerProduits()
        {
            foreach (var p in produitController.GetAll())
                Console.WriteLine(p);
        }

        private void ListerProduitsParCategorie()
        {
            Console.WriteLine("=== Choisissez une catégorie ===");
            foreach (var c in categorieController.GetAll())
                Console.WriteLine(c);

            Console.Write("ID catégorie : ");
            int idCat = int.Parse(Console.ReadLine()!);
            var categorie = categorieController.GetById(idCat);
            if(categorie == null)
            {
                Console.WriteLine("Catégorie non trouvée !");
                return;
            }

            foreach (var p in produitController.GetByCategorie(categorie))
                Console.WriteLine(p);
        }

        private void ProduitLePlusCher()
        {
            var p = produitController.GetProduitLePlusCher();
            Console.WriteLine(p != null ? p.ToString() : "Aucun produit trouvé.");
        }
    }
}
