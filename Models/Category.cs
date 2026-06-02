using System.ComponentModel.DataAnnotations;

namespace ZiyaliDairyMVC.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Description { get; set; }

        public List<Product>? Products { get; set; }
    }
}