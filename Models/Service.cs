using System.ComponentModel.DataAnnotations.Schema;

namespace LaundromatPOS.Models
{
    [Table("services")]
    public class Service
    {
        [Column("service_id")]
        public int ServiceId { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("price_per_unit")]
        public decimal PricePerUnit { get; set; }
    }
}
