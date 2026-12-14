using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace on_bai_01.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Khong duoc de trong ten san pham")]
        public string? Name { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Gia phai lon hon 0")]
        public decimal Price { get; set; }
        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
