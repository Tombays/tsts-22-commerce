using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace tsts_22_commerce.Models
{
    public enum MovementType
    {
        In,
        Out
    }

    public class StockMovement
    {
        [Key]
        public int Id { get; set; }

        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [Required]
        public MovementType Type { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше 0")]
        public int Quantity { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        [StringLength(500, ErrorMessage = "Комментарий не более 500 символов")]
        public string Comment { get; set; }

        // Опциональный пользователь
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // Вычисляемые свойства для отображения в UI
        [NotMapped]
        public string TypeDisplay => Type == MovementType.In ? "Приход" : "Расход";

        [NotMapped]
        public string DateDisplay => Date.ToString("dd.MM.yyyy HH:mm");
    }
}
