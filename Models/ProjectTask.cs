using System.ComponentModel.DataAnnotations;

namespace ProjectManagementSystem.Models
{
    public class ProjectTask
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Görev başlığı zorunludur.")]
        public string Title { get; set; }

        public string Description { get; set; }

        public int Status { get; set; } = 0;

        public int ProjectId { get; set; }
        public Project Project { get; set; }

        public string AssignedToId { get; set; }
        public AppUser AssignedTo { get; set; }
    }
}