using System.ComponentModel.DataAnnotations;
using ArtGalleryMini.Web.Validation;
using ArtGalleryMini.Data.Enums;
using System.Runtime.CompilerServices;

namespace ArtGalleryMini.Web.ViewModels.ArtPieces
{
    public class ArtPiecesCreateViewModel
    {
        [Display(Name = "Заглавие")]
        [Required(ErrorMessage = "Въведете заглавие.")]
        [StringLength(100, MinimumLength = 2,
       ErrorMessage = "Заглавието трябва да е от 2 до 100 символа.")]
        public string Title { get; set; } = string.Empty;
        [Display(Name = "Описание")]
        [Required(ErrorMessage = "Въведете описание.")]
        [StringLength(2000, ErrorMessage ="Описанието е до 2000 символа")]
        public string Description {  get; set; } = string.Empty;
        [Display(Name = "Вид на произведението")]
        [Required(ErrorMessage = "Изберете вид")]
        [EnumDataType(typeof(ArtType), ErrorMessage = "Изберете валиден вид")]
        public ArtType? ArtType { get; set; }

        [Display(Name = "Дата на създаване")]
        [Required(ErrorMessage = "Въведете дата на създаване")]
        [DataType(DataType.Date)]
        [NotFutureDate]
        public DateOnly? CreationDate {  get; set; }

        [Display(Name = "Име на автор")]
        [Required(ErrorMessage = "Въведете име на автор")]
        [StringLength(50,MinimumLength = 2, ErrorMessage = "Името на автора трябва да е от 2 до 100 символа.")]
        public string AuthorName { get; set; } = string.Empty;
    }
}
