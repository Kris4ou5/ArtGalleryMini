using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArtGalleryMini.Data;
using ArtGalleryMini.Data.Entities;
using ArtGalleryMini.Data.Enums;
using ArtGalleryMini.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using ArtGalleryMini.Services;
using ArtGalleryMini.Services.DTOs.ArtPieces;

namespace ArtGalleryMini.Services
{
    public class ArtPieceService : IArtPieceService
    {
        private readonly GalleryDbContext _dbContext;

        public ArtPieceService(GalleryDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Create(ArtPieceCreateDto dto)
        {
            var author = await _dbContext.Authors
        .FirstOrDefaultAsync(a => a.Name == dto.AuthorName);

            if (author is null)
            {
                author = new Author
                {
                    Id = Guid.NewGuid(),
                    Name = dto.AuthorName
                };

                _dbContext.Authors.Add(author);
            }

            var artPiece = new ArtPiece
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Description = dto.Description,
                ArtType = dto.ArtType,
                CreationDate = dto.CreationDate,
                Author = author,
                AuthorId = author.Id
            };

            _dbContext.Pieces.Add(artPiece);
            await _dbContext.SaveChangesAsync();
        }

        public Task<List<ArtPieceListDto>> GetAll()
        {
            return _dbContext.Pieces.OrderBy(a => a.Title)
                .Select(a => new ArtPieceListDto{
                    ArtPieceId = a.Id,Title = a.Title,AuthorName = a.Author.Name,ArtType = a.ArtType
                 }).ToListAsync();

        }

        public Task<bool> ExistsAsync(string title, string authorName, DateOnly creationDate)
        {
            return _dbContext.Pieces.AnyAsync(piece =>
        piece.Title == title &&
        piece.Author.Name == authorName &&
        piece.CreationDate == creationDate);

        }

        
    }
}
