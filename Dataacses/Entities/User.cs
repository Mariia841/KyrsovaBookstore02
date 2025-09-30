using System.ComponentModel.DataAnnotations;

namespace KyrsovaBookstore.Entities
{
    class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string PasswordHash { get; set; }
    }
}