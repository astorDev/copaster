namespace Copaster.Replace;

public static class Replacer
{
    public static void ReplaceInFolder(string folderPath, string from, string to)
    {
        ReplaceInFileContents(folderPath, from, to);
        RenameFiles(folderPath, from, to);
        RenameFolders(folderPath, from, to);
    }

    static void ReplaceInFileContents(string folderPath, string from, string to)
    {
        var directoryInfo = new DirectoryInfo(folderPath);
        var files = directoryInfo.EnumerateFilesExcludingHiddenDirectories();
        
        foreach (var file in files)
        {
            var content = File.ReadAllText(file.FullName);
            if (!content.Contains(from)) continue;
            File.WriteAllText(file.FullName, content.Replace(from, to));
        }
    }

    static void RenameFiles(string folderPath, string from, string to)
    {
        var directoryInfo = new DirectoryInfo(folderPath);
        var files = directoryInfo.EnumerateFilesExcludingHiddenDirectories();
        
        foreach (var file in files)
        {
            var name = file.Name;
            if (!name.Contains(from)) continue;
            var newPath = Path.Combine(file.DirectoryName!, name.Replace(from, to));
            File.Move(file.FullName, newPath);
        }
    }

    static void RenameFolders(string folderPath, string from, string to)
    {
        var directoryInfo = new DirectoryInfo(folderPath);
        var directories = directoryInfo.EnumerateDirectoriesExcludingHiddenDirectories().OrderByDescending(d => d.FullName.Length);

        foreach (var directory in directories)
        {
            var path = directory.FullName;
            var name = directory.Name;
            if (!name.Contains(from)) continue;
            var parent = directory.Parent!.FullName;
            var updatedName = name.Replace(from, to);
            var newPath = Path.Combine(parent, updatedName);
            Directory.Move(path, newPath);
        }
    }
}

public static class DirectoryExtensions
{
    public static IEnumerable<FileInfo> EnumerateFilesExcludingHiddenDirectories(this DirectoryInfo directory)
    {
        var files = directory.EnumerateFiles();
        var visibleDirectories = directory.EnumerateDirectories().Where(d => !d.Name.StartsWith('.'));
        var filesInVisibleDirectories = visibleDirectories.SelectMany(d => d.EnumerateFilesExcludingHiddenDirectories());
        return files.Concat(filesInVisibleDirectories);
    }

    public static IEnumerable<DirectoryInfo> EnumerateDirectoriesExcludingHiddenDirectories(this DirectoryInfo directory)
    {
        var visibleDirectories = directory.EnumerateDirectories().Where(d => !d.Name.StartsWith('.')).ToArray();
        return visibleDirectories.SelectMany(d => d.EnumerateDirectoriesExcludingHiddenDirectories())
            .Concat(visibleDirectories);
    }
}
