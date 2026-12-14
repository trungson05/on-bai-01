using System.ComponentModel.DataAnnotations;

namespace on_bai_01.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Khong duoc de trong ten danh muc")]
        public string? Name { get; set; }
        public List<Product>? Products { get; set; }=new List<Product>();
    }
}
