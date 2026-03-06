using System.ComponentModel.DataAnnotations.Schema;

namespace Dongauzer.Models
{
    [Table("customers")]
    public class Customer
    {
        [Column("id")]
        public long Id { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        [Column("address")]
        public string? Address { get; set; }
    }
}