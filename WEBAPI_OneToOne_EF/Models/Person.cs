using System.ComponentModel.DataAnnotations;

namespace WEBAPI_OneToOne_EF.Models
{
    public class Person
    {
        [Key]
        public int PersonId { get; set; }
        public string Name { get; set; }

        //navigational property
        public Passport Passport { get; set; }
    }
}
