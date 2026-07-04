using System.ComponentModel.DataAnnotations;

namespace BblDevFest.Models
{
    public class User
    {
        public long Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Website { get; set; }
    }
}
