using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDogApp.Infrastructure.Data.Domain;

    public class Dog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = null!;

        public string? ImageUrl { get; set; }

        [Required]
        public int BreedId { get; set; }

        [ForeignKey(nameof(BreedId))]
        public virtual Breed Breed { get; set; } = null!;
    }
