using System;

namespace StockManagAPI.Models
{
    //[Table("StockExits")] 
    public class StockExit
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int QuantityRemoved { get; set; }
        public DateTime ExitDate { get; set; } = DateTime.Now;
        public string? Reason { get; set; }
        public string? Source { get; set; }
        public Product? Product { get; set; }
    }
}
