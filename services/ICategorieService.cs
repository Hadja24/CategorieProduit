using System.Collections.Generic;
using ProduitApp.Entity;

namespace ProduitApp.Service.Interface
{
    public interface ICategorieService
    {
        void AjouterCategorie(Categorie categorie);
        List<Categorie> ListerCategories();
        Categorie TrouverCategorieParId(int id);
    }
}
