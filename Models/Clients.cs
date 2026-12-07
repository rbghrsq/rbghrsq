using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IpoFormPrinting.Models
{
    // Change "Clients" below if your SQL table has a different exact name
    [Table("Clients")]
    public class Client
    {
        [Key]
        [Column("id", TypeName = "numeric(18, 0)")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal Id { get; set; }

        [Display(Name = "Master Code")]
        public decimal? MstCod { get; set; }

        [Display(Name = "Main Group")]
        [StringLength(50)]
        public string? MainGrp { get; set; }

        [Display(Name = "Sub Group")]
        [StringLength(50)]
        public string? SubGrp { get; set; }

        [Required(ErrorMessage = "Client Name is required")]
        [Display(Name = "Client Name")]
        [StringLength(50)]
        public string? CliNam { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [StringLength(50)]
        public string? City { get; set; }

        [Display(Name = "Pin Code")]
        [StringLength(6)]
        public string? PinCod { get; set; }

        [Display(Name = "PAN No")]
        [StringLength(10)]
        public string? PanNo { get; set; }

        [Display(Name = "Demat No")]
        [StringLength(16)]
        public string? DematNo { get; set; }

        [Display(Name = "Mobile No")]
        [StringLength(10)]
        public string? MobNo { get; set; }

        [Display(Name = "Email ID")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [StringLength(100)]
        public string? EmailId { get; set; }

        [Display(Name = "Ref No")]
        [StringLength(50)]
        public string? RefNo { get; set; }

        [Display(Name = "Bank Name")]
        [StringLength(50)]
        public string? Bank { get; set; }

        [Display(Name = "Bank Branch")]
        [StringLength(50)]
        public string? BankBr { get; set; }

        [Display(Name = "Bank Location")]
        [StringLength(50)]
        public string? BankLocation { get; set; }

        [Display(Name = "Bank A/C No")]
        [StringLength(50)]
        public string? BankAcNo { get; set; }

        [Display(Name = "UPI ID")]
        [StringLength(50)]
        public string? UpiId { get; set; }

        [Display(Name = "Broker Code")]
        [StringLength(50)]
        public string? BrokerCode { get; set; }
    }
}
