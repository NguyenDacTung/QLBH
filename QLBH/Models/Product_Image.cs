using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLBH.Models
{
    public class Product_Image
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string ImageUrl { get; set; } = string.Empty;

        // Khóa ngoại liên kết với Product
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
