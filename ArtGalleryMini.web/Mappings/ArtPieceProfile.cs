using AutoMapper;
using ArtGalleryMini;
using ArtGalleryMini.Web.ViewModels.ArtPieces;
using ArtGalleryMini.Services.DTOs.ArtPieces;

namespace ArtGalleryMini.Web.Mappings
{
    public class ArtPieceProfile : Profile
    {
        public ArtPieceProfile() 
        {
            CreateMap<ArtPiecesCreateViewModel, ArtPieceCreateDto>();
        }    
    }
}
