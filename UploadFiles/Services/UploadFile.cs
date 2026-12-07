using Microsoft.EntityFrameworkCore;
using UploadFiles.Models;
using UploadFiles.Services.Interfaces;

namespace UploadFiles.Services
{
    public partial class UploadFile : IUploadFile
    {
        private readonly FilestoreContext _context;

        public UploadFile(FilestoreContext context)
        {
            _context = context;
        }

        public Task<Models.File?> DownloadAsync(Guid id)
        {
            return _context.Files.AsNoTracking().SingleOrDefaultAsync(file => file.Id == id);
        }

        public async Task<Guid> UploadAsync(IFormFile formfile)
        {
            await using var stream = new MemoryStream();
            await formfile.CopyToAsync(stream);

            var file = new Models.File
            {
                Id = Guid.NewGuid(),
                FileData = stream.ToArray(),
                FileName = Path.GetFileName(formfile.FileName),
                ContenType = string.IsNullOrWhiteSpace(formfile.ContentType)
                    ? "application/octet-stream"
                    : formfile.ContentType,
                RegTime = DateTime.UtcNow
            };

            await _context.Files.AddAsync(file);
            await _context.SaveChangesAsync();

            return file.Id;
        }
    }
}
