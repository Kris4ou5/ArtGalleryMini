using ArtGalleryMini.Data;
using ArtGalleryMini.Data.Enums;
using ArtGalleryMini.Services;
using ArtGalleryMini.Services.Contracts;
using ArtGalleryMini.Web.ViewModels;
using ArtGalleryMini.Web.ViewModels.ArtPieces;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Mvc;
using ArtGalleryMini.Web;
using AutoMapper;
using ArtGalleryMini.Services.DTOs.ArtPieces;


namespace ArtGalleryMini.Web.Controllers
{
    public class ArtPieceController : Controller
    {
        private readonly IArtPieceService _artPieceService;
        private readonly IMapper _mapper;
        public ArtPieceController(IArtPieceService Service, IMapper mapper)
        {
            _artPieceService = Service;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var model = new ArtPiecesIndexViewModel
            {
                ArtPieces = await _artPieceService.GetAll()
            };

            return View(model);
        }

        
        public IActionResult Add()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ArtPiecesCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _artPieceService.ExistsAsync(
       model.Title, model.AuthorName, model.CreationDate!.Value))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Вече има произведение със същото заглавие, автор и дата.");

                return View(model);
            }

            var dto = _mapper.Map<ArtPieceCreateDto>(model);
            await _artPieceService.Create(dto);

            return RedirectToAction(nameof(Index));
        }





    }
}
