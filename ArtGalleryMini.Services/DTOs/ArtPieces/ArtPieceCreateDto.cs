using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArtGalleryMini.Data.Enums;

namespace ArtGalleryMini.Services.DTOs.ArtPieces
{
    public class ArtPieceCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ArtType ArtType { get; set; }
        public DateOnly CreationDate { get; set; }
        public string AuthorName { get; set; } = string.Empty;
    }
}
