using System.IO;
using System.Threading.Tasks;
using HotChocolate.Types; // for IFile

public static class FileHelper
{
    public static async Task<string> SaveImageFileAsync(IFile file, string folderName)
    {
        var uploadsFolder = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderName);
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}_{file.Name}";
        var filePath =  System.IO.Path.Combine(uploadsFolder, fileName);

        await using var stream = File.Create(filePath);
        await file.CopyToAsync(stream);

        // Return a relative path like "/uploads/abc.jpg"
        return System.IO.Path.Combine(folderName, fileName).Replace("\\", "/");
    }
}
