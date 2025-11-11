using ProduitApp.Entity;
using ProduitApp.Service;
using System.Collections.Generic;

namespace ProduitApp.Controller
{
    public class ProduitController
    {
        private readonly ProduitService _service;
        public ProduitController(ProduitService service)
        {
            _service = service;
        }

        public string AjouterProduit(int id, string libelle, double prix, int qteStock, Categorie categorie)
        {
            if (string.IsNullOrWhiteSpace(libelle) || prix <= 0 || qteStock < 0)
                return "Données produit invalides.";

            var produit = new Produit(id, libelle, prix, qteStock, categorie);
            _service.AjouterProduit(produit);
            return "Produit ajouté avec succès.";
        }

        public List<Produit> GetAll()
        {
            return _service.ListerProduits();
        }

        public List<Produit> GetByCategorie(Categorie categorie)
        {
            return _service.ListerParCategorie(categorie);
        }

        public Produit? GetProduitLePlusCher()
        {
            return _service.ProduitLePlusCher();
        }
    }
}
