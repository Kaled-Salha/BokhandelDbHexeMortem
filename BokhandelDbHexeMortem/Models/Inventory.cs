namespace BokhandelDbHexeMortem.Models
{
    public class Inventory
    {
        public int Quantity { get; set; }
        public string ISBN13 { get; set; }
        public int StoreId { get; set; }
        public Book Book { get; set; }
    }
}
