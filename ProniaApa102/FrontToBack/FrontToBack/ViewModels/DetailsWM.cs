using FrontToBack.Models;

namespace FrontToBack.ViewModels
{
    public class DetailsWM
    {
        public Product Product { get; set; }
        public List<Product> RelatedProducts { get; set; }
    }
}
