namespace BokhandelDbHexeMortem.Models
{
    public class OrderItem
    {
        public int OrderId { get; set; }
        public string ISBN13 { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
