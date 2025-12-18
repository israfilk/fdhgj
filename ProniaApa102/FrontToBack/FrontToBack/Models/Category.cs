using System.ComponentModel.DataAnnotations;

namespace FrontToBack.Models
{
    public class Category : BaseEntity
    {
        [Required(ErrorMessage ="Boş Olmaz")]
        [MaxLength(25, ErrorMessage ="25 dene yuxari yaza bilmersen")]
        public string? Name { get; set; }
        public List<Product>? Products { get; set; }
    }
}
