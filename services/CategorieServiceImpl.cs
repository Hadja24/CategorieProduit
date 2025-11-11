using System.Collections.Generic;
using ProduitApp.Entity;

namespace ProduitApp.Service
{
    public class CategorieService
    {
        private List<Categorie> categories = new();

        public void AjouterCategorie(Categorie categorie)
        {
            categories.Add(categorie);
        }

        public List<Categorie> ListerCategories()
        {
            return categories;
        }

        public Categorie? TrouverCategorieParId(int id)
        {
            return categories.Find(c => c.Id == id);
        }
    }
}
