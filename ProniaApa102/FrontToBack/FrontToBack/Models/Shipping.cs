namespace FrontToBack.Models
{
    public class Shipping:BaseEntity
    {
        public string ShippingTitle { get; set; } 
        public string ShippingDescription { get; set; }
        public int Order {  get; set; }
    }
}
