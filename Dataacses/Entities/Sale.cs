using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KyrsovaBookstore.Entities
{
    class Sale
    {
        public int Id { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; } 

        public DateTime Date { get; set; }

        public int Quantity { get; set; }

        public decimal TotalPrice { get; set; }
    }
}