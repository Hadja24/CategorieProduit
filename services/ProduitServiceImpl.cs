using System.Collections.Generic;
using System.Linq;
using ProduitApp.Entity;

namespace ProduitApp.Service
{
    public class ProduitService
    {
        private List<Produit> produits = new();

        public void AjouterProduit(Produit produit)
        {
            produits.Add(produit);
        }

        public List<Produit> ListerProduits()
        {
            return produits;
        }

        public List<Produit> ListerParCategorie(Categorie categorie)
        {
            return produits.Where(p => p.Categorie.Id == categorie.Id).ToList();
        }

        public Produit? ProduitLePlusCher()
        {
            return produits.OrderByDescending(p => p.Prix).FirstOrDefault();
        }
    }
}
