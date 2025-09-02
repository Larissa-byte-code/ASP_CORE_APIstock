using System;

namespace StockManagAPI.Models
{
    public class StockEntry
    {
        public int Id { get; set; }                  // Identifiant unique
        public int ProductId { get; set; }           // Référence au produit
        public int QuantityAdded { get; set; }       // Quantité ajoutée
        public DateTime EntryDate { get; set; }  = DateTime.Now;    // Date d’entrée
        public string? Source { get; set; }          // Fournisseur ou origine

        // Navigation (optionnel si tu veux inclure le produit lié)
        public Product? Product { get; set; }
    }
}
