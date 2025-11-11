using System.Collections.Generic;
using ProduitApp.Entity;

namespace ProduitApp.Service.Interface
{
    public interface IProduitService
    {
        void AjouterProduit(Produit produit);
        List<Produit> ListerProduits();
        List<Produit> ListerParCategorie(Categorie categorie);
        Produit ProduitLePlusCher();
    }
}
