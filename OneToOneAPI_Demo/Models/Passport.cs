using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OneToOneAPI_Demo.Models
{
    public class Passport
    {
        [Key, ForeignKey("Person")] // PersonId acts as both PK and FK
        public int PersonId { get; set; }

        [Required]
        [MaxLength(20)]
        public string PassportNumber { get; set; }

        [Required]
        public DateTime IssueDate { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        // Navigation property
        public Person Person { get; set; }
    }
}
