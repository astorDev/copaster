namespace Copaster;

public partial record File(string Path)
{
    public string Name => System.IO.Path.GetFileName(Path);

    public bool Exists => System.IO.File.Exists(Path);

    public string FullPath => System.IO.Path.GetFullPath(Path);

    public Folder Folder => new(System.IO.Path.GetDirectoryName(FullPath) ?? throw new ("Wasn't able to determine file parent folder"));

    public string PathRelativeTo(Folder folder) => System.IO.Path.GetRelativePath(folder.FullPath, FullPath);
}