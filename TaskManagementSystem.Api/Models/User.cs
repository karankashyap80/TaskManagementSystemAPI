
using Octokit;
using System.ComponentModel.DataAnnotations;
namespace TaskManagementSystem.Api.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "User";
        public int? TeamId { get; set; }
        public Team? Team { get; set; }
    }
}

    
    

