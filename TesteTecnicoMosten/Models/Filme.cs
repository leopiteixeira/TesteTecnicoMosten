using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace TesteTecnicoMosten.Models
{
    public class Filme
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? Titulo { get; set; }

        [Required]
        [StringLength(50)]
        public string? Genero { get; set; }

        [Required]
        [StringLength(300)]
        public string? Descricao { get; set; }

        public byte[]? Imagem { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Gostei { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int NaoGostei { get; set; }
    }
}
