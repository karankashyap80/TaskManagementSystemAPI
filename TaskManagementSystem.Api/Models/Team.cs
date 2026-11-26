using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace TaskManagementSystem.Api.Models
{
    public class Team
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string TeamName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
