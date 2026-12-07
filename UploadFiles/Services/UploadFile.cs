using UploadFiles.Models;

namespace UploadFiles.Services
{
    public class UploadFile : IUploadFile
    {
        private readonly FilestoreContext _context;

        public UploadFile(FilestoreContext context)
        {
            _context = context;
        }

        public Task<object> UploadAsync(IFormFile formfile)
        {
            throw new NotImplementedException();
        }

        public Task<object> DownloadAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
