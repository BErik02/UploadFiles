using System;
using System.Collections.Generic;

namespace UploadFiles.Models;

public partial class File
{
    public Guid Id { get; set; }

    public byte[] FileData { get; set; } = Array.Empty<byte>();

    public string FileName { get; set; } = string.Empty;

    public string ContenType { get; set; } = "application/octet-stream";

    public DateTime RegTime { get; set; }
}
