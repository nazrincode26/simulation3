using System.ComponentModel.DataAnnotations;

namespace simulation3.Areas.ViewModel.PositionVM
{
    public class UpdatePositionVM
    {
        [Required(ErrorMessage = "required too name")]
        [StringLength(50, ErrorMessage = "up.Write retry Name")]
        [MinLength(3, ErrorMessage = "up.Write retry Name")]
        public string Name { get; set; }
        public int Id { get; set; }
    }
}
