using System.ComponentModel.DataAnnotations;

namespace ArtGalleryMini.Web.ViewModels.ArtPieces
{
    public class ArtPiecesCreateViewModel
    {
        [Display(Name = "Заглавие")]
        [Required(ErrorMessage = "Въведете заглавие.")]
        [StringLength(100, MinimumLength = 2,
       ErrorMessage = "Заглавието трябва да е от 2 до 100 символа.")]
        public string Title { get; set; } = string.Empty;

        public string Description {  get; set; } = string.Empty;

        public 
    }
}
