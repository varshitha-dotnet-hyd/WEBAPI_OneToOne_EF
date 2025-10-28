using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WEBAPI_OneToOne_EF.Models
{
    public class Passport
    {
        [Key, ForeignKey("Person")]
        public int PersonId { get; set; }
        public int PassportNumber { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly ExpiryDate { get; set; }
        //navigational property
        public Person Person { get; set; }
    }
}
