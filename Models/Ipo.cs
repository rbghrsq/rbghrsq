using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IpoFormPrinting.Models
{
    [Table("Ipo")]
    public class Ipo
    {
        [Key]
        [Column("id", TypeName = "numeric(18, 0)")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal Id { get; set; }

        [Display(Name = "IPO Name")]
        [StringLength(50)]
        public string? IpoNam { get; set; }

        [Display(Name = "Script Code")]
        [StringLength(50)]
        public string? ScriptCode { get; set; }

        [Display(Name = "Min Qty")]
        public double? MinQty { get; set; }

        [Display(Name = "Bid Price")]
        [Column(TypeName = "money")]
        public decimal? BidPrice { get; set; }

        [Display(Name = "Bid Amount")]
        [Column(TypeName = "money")]
        public decimal? BidAmt { get; set; }

        [Display(Name = "Max Lot")]
        public double? MaxLot { get; set; }

        [Display(Name = "Bid Start Date")]
        [DataType(DataType.Date)]
        [Column(TypeName = "date")]
        public DateTime? BidStDate { get; set; }

        [Display(Name = "Bid End Date")]
        [DataType(DataType.Date)]
        [Column(TypeName = "date")]
        public DateTime? BidEndDate { get; set; }
    }
}
