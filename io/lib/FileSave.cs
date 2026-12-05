namespace Copaster;

public enum FileSaveType
{
    Created,
    Overwritten
}

public static class FileSaveExtensions
{
    public static FileSave SaveContent(this Copaster.File file, string content)
    {
        var saveType = file.Exists ? FileSaveType.Overwritten : FileSaveType.Created;
        file.UseContent(content).Save();
        return new FileSave(file, saveType);
    }
}

public record FileSave(Copaster.File File, FileSaveType SaveType);
