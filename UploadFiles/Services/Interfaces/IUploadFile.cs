namespace UploadFiles.Services.Interfaces
{
    public interface IUploadFile
    {
        Task<object> UploadAsync(IFormFile formfile);
        Task<object> DownloadAsync(Guid id);
    }
}
