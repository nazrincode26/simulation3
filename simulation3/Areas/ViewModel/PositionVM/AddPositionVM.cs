using System.ComponentModel.DataAnnotations;

namespace simulation3.Areas.ViewModel.PositionVM
{
    public class AddPositionVM
    {
        [Required(ErrorMessage = "required too name")]
        [StringLength(50, ErrorMessage = "Write retry Name")]
        [MinLength(3, ErrorMessage = "Write retry Name")]
        public string Name { get; set; }
    }
}
