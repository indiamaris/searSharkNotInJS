using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DogApi.Models
{
    [Table("dogs")]
    public class Dog
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("apelido")]
        public string Apelido { get; set; } = string.Empty;

        [Column("status_atual")]
        public bool StatusAtual { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class CreateDogRequest
    {
        public string Nome { get; set; } = string.Empty;
        public string Apelido { get; set; } = string.Empty;
    }

    public class UpdateDogRequest
    {
        public string? Nome { get; set; }
        public string? Apelido { get; set; }
    }

    public class UpdateDogStatusRequest
    {
        public bool StatusAtual { get; set; }
    }
}
