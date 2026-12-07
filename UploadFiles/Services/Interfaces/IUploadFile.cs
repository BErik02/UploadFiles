namespace UploadFiles.Services.Interfaces
{
    public interface IUploadFile
    {
        Task<Guid> UploadAsync(IFormFile formfile);
        Task<Models.File?> DownloadAsync(Guid id);
    }
}
