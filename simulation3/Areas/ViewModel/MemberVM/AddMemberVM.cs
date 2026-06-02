using simulation3.Models;
using System.ComponentModel.DataAnnotations;

namespace simulation3.Areas.ViewModel.MemberVM
{
    public class AddMemberVM
    {
        [Required (ErrorMessage ="required too name")]
        [StringLength (50, ErrorMessage ="Write retry Name")]
        [MinLength (3, ErrorMessage = "Write retry Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "required too Description")]
        [StringLength(50, ErrorMessage = "Write retry Description")]
        [MinLength(3, ErrorMessage = "Write retry Description")]
        public string Description { get; set; }

        [Required(ErrorMessage = "required too SurName")]
        [StringLength(50, ErrorMessage = "Write retry SurName")]
        [MinLength(3, ErrorMessage = "Write retry SurName")]
        public string SurName { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile imageFile {  get; set; }
        [Required(ErrorMessage = "required too SurName")]
        public int PositionId { get; set; }
    }
}
