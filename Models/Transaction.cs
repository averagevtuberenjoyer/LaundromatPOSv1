using System.ComponentModel.DataAnnotations.Schema;

namespace LaundromatPOS.Models
{
    [Table("transactions")]
    public class Transaction
    {

        [Column("transaction_id")]
        public int TransactionId { get; set; }

        [Column("customer_name")]
        public string CustomerName { get; set; }

        [Column("phone_number")]
        public string PhoneNumber { get; set; }

        [Column("service_id")]
        public int ServiceId { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("total")]
        public decimal Total { get; set; }

        [Column("status")]
        public string Status { get; set; }

        [Column("date_created")]
        public DateTime DateCreated { get; set; }

        public Service Service { get; set; }

    }
}
