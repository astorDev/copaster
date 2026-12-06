# User Apps Folder

User-specific location for installed applications

| OS      | Path                      | Reasoning |
| ------- | ------------------------- | --------- |
| macOS   | `~/Applications`          | A conventional per-user location; Apple documents `/Applications` for apps intended for all users, but no equivalent standard variable for `~/Applications` ([Apple documentation](https://developer.apple.com/library/archive/documentation/FileManagement/Conceptual/FileSystemProgrammingGuide/FileSystemOverview/FileSystemOverview.html)). |
| Windows | `%LOCALAPPDATA%\Programs` | Windows identifies this as the per-user Programs known folder, `FOLDERID_UserProgramFiles` ([Microsoft documentation](https://learn.microsoft.com/en-us/windows/win32/shell/knownfolderid#folderid-userprogramfiles)). |
| Linux   | `~/.local/bin`            | The XDG Base Directory Specification says user-specific executables may be stored here ([XDG specification](https://specifications.freedesktop.org/basedir/latest/#variables)). |


## Library Use

```csharp
Copaster.Folder userApps = Copaster.Folder.UserAppsForCurrentOs();
```

## CLI Use

Get full path for the folder in current system via:

```sh
userapps-folder
```



