using ArtGalleryMini.Data;
using ArtGalleryMini.Data.Enums;
using ArtGalleryMini.Services;
using ArtGalleryMini.Services.Contracts;
using ArtGalleryMini.Web.ViewModels;
using ArtGalleryMini.Web.ViewModels.ArtPieces;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Mvc;
using ArtGalleryMini.Web;


namespace ArtGalleryMini.Web.Controllers
{
    public class ArtPieceController : Controller
    {
        private readonly IArtPieceService _artPieceService;

        public ArtPieceController(IArtPieceService Service)
        {
            _artPieceService = Service;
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

            await _artPieceService.Create(
                model.Title,
                model.Description,
                model.ArtType!.Value,
                model.CreationDate!.Value,
                model.AuthorName);

            return RedirectToAction(nameof(Index));
        }





    }
}
