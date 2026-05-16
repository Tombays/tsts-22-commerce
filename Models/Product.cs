using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace tsts_22_commerce.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Название должно быть от 2 до 200 символов")]
        public string Name { get; set; }

        [Required(ErrorMessage = "SKU обязателен")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "SKU должен быть от 3 до 50 символов")]
        public string SKU { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Остаток не может быть отрицательным")]
        public int Quantity { get; set; }

        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        public virtual ICollection<StockMovement> Movements { get; set; } = new List<StockMovement>();

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
