using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace tsts_22_commerce.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя пользователя обязательно")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Имя должно быть от 2 до 100 символов")]
        public string Name { get; set; }

        public virtual ICollection<StockMovement> Movements { get; set; } = new List<StockMovement>();
    }
}
