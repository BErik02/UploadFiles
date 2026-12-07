using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UploadFiles.Services.Interfaces;

namespace UploadFiles.Controllers
{
    [Route("files")]
    [ApiController]
    public class UploadFilesController : ControllerBase
    {
        private readonly IUploadFile _uploadFileService;
        public UploadFilesController(IUploadFile uploadFileService)
        {
            _uploadFileService = uploadFileService;
        }
        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] IFormFile? file)
        {
            if (file is null || file.Length == 0)
            {
                return BadRequest("A feltöltendő fájl nem lehet üres.");
            }

            var fileId = await _uploadFileService.UploadAsync(file);
            return CreatedAtAction(nameof(Download), new { id = fileId }, new { fileId });
        }
        [HttpGet("download/{id}")]
        public async Task<IActionResult> Download(Guid id)
        {
            var download = await _uploadFileService.DownloadAsync(id);

            if (download == null)
            {
                return NotFound();
            }

            return File(download.FileData, download.ContenType, download.FileName);
        }
}
}
