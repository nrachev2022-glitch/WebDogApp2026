using System.ComponentModel.DataAnnotations;

namespace WebDogApp.Infrastructure.Data.Domain;

    public class Breed
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;
    }
