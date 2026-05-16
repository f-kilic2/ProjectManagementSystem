using System.ComponentModel.DataAnnotations;

namespace ProjectManagementSystem.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Proje adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }

        public string ManagerId { get; set; }
        public AppUser Manager { get; set; }

        public ICollection<ProjectTask> Tasks { get; set; }
    }
}