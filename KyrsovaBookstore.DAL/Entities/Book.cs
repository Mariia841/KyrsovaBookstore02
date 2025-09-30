using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KyrsovaBookstore.Entities
{
    class Book
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        public int PublisherId { get; set; }
        public Publisher Publisher { get; set; } = null!;

        public int PageCount { get; set; }

        public string Genre { get; set; } = null!;

        public int Year { get; set; }

        public decimal CostPrice { get; set; }

        public decimal SalePrice { get; set; }

        
        public int? PreviousBookId { get; set; }
        public Book? PreviousBook { get; set; }

       
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}