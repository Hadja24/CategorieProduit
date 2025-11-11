namespace ProduitApp.Entity
{
    public class Produit
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public double Prix { get; set; }
        public int QteStock { get; set; }
        public Categorie Categorie { get; set; }

        public double MontantEnStock => Prix * QteStock;

        public Produit(int id, string libelle, double prix, int qteStock, Categorie categorie)
        {
            Id = id;
            Libelle = libelle;
            Prix = prix;
            QteStock = qteStock;
            Categorie = categorie;
        }

        public override string ToString()
        {
            return $"{Id,-5} {Libelle,-15} {Prix,8:C} {QteStock,5} {Categorie.Libelle,-10} {MontantEnStock,10:C}";
        }
    }
}
