using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IpoFormPrinting.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column(TypeName = "numeric(18, 0)")]
        public decimal Id { get; set; }

        [StringLength(50)]
        public string? UName { get; set; }

        [StringLength(50)]
        public string? UPass { get; set; }

        [StringLength(10)]
        public string? UMobno { get; set; }

        [StringLength(200)]
        public string? UAddress { get; set; }

        [StringLength(50)]
        public string? UCity { get; set; }

        [StringLength(200)]
        public string? UEmailId { get; set; }
    }
}
