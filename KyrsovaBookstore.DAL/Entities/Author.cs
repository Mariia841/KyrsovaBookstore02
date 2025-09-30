using System.ComponentModel.DataAnnotations;

namespace KyrsovaBookstore.Entities
{
    class Author
    {
        public int Id { get; set; }

        public string Name { get; set; } 

        public string Surname { get; set; } 

        public string? Lastname { get; set; }

        public DateTime Birthday { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}