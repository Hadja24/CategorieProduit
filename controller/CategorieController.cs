using ProduitApp.Entity;
using ProduitApp.Service;
using System.Collections.Generic;

namespace ProduitApp.Controller
{
    public class CategorieController
    {
        private readonly CategorieService _service;
        public CategorieController(CategorieService service)
        {
            _service = service;
        }

        public string AjouterCategorie(int id, string libelle)
        {
            if (string.IsNullOrWhiteSpace(libelle))
                return "Libellé invalide.";

            var categorie = new Categorie(id, libelle);
            _service.AjouterCategorie(categorie);
            return "Catégorie ajoutée avec succès.";
        }

        public List<Categorie> GetAll()
        {
            return _service.ListerCategories();
        }

        public Categorie? GetById(int id)
        {
            return _service.TrouverCategorieParId(id);
        }
            }
}
