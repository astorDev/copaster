# Local Tools Folder

Provides cross-platform path to folder for storing user-scoped tools like `npx`, `dotnet tool` CLIs and similar. As demonstrated in the [references](#references) there's no undisputed industry standard. Nevertheless, the same reference demonstrate that the most popular pattern is `(user-folder)/.<name>` as used by `bun`, `deno`, `dotnet`, `cargo` and a few others. This approach is taken by this module, too:

| OS      | Path                  |
| ------- | --------------------- |
| MacOs   | `~/.<tool-name>`      |
| Linux   | `~/.<tool-name>`      |
| Windows | `%USERPROFILE%\.deno` |

This module is all about providing a convenient way of using those tools folder:

- To prevent occassional use of the module it always require tool name and ensures it is prefixed with `.` for return
- Since the folder is most likely is used to create or paste files there, the module ensures the folder is created on calls by default. `ensureCreated`/`--ensure-created` flag can be set to false to prevent this behaviour.

## CLI Use

```sh
copaster-folders-local-tools tool-a/bundles [--ensure-created=true/false]
```

Ensures the `.tool-a/bundles` folder inside the user profile folder exists (unless `--ensure-created` set to `false`) and returns the folder absolute-ish path to stdout:

```text
~/.tool-a
```

## Lib Use

```csharp
Copaster.Folder f = Copaster.Folder.LocalTool("tool-a/bundles", ensuredCreated: false);
```

## References

| Tool                       | MacOS                                                | Linux                                   | Windows                                      |
| -------------------------- | ---------------------------------------------------- | --------------------------------------- | -------------------------------------------- |
| npm global packages        | `~/Library/pnpm` or npm prefix                       | `~/.npm` or npm prefix                  | `%AppData%\npm`                              |
| pnpm global packages       | `~/Library/pnpm`                                     | `~/.local/share/pnpm`                   | `%LOCALAPPDATA%\pnpm`                        |
| Yarn global packages       | `~/.yarn`                                            | `~/.yarn`                               | `%LOCALAPPDATA%\Yarn\Data\global`            |
| Bun global packages        | `~/.bun`                                             | `~/.bun`                                | `%USERPROFILE%\.bun`                         |
| Deno executables           | `~/.deno/bin`                                        | `~/.deno/bin`                           | `%USERPROFILE%\.deno\bin`                    |
| .NET global tools          | `~/.dotnet/tools`                                    | `~/.dotnet/tools`                       | `%USERPROFILE%\.dotnet\tools`                |
| Rust Cargo binaries        | `~/.cargo/bin`                                       | `~/.cargo/bin`                          | `%USERPROFILE%\.cargo\bin`                   |
| Go-installed binaries      | `~/go/bin`                                           | `~/go/bin`                              | `%USERPROFILE%\go\bin`                       |
| pip user scripts           | `~/Library/Python/<version>/bin`                     | `~/.local/bin`                          | `%APPDATA%\Python\Python<version>\Scripts`   |
| pipx applications          | `~/.local/bin`                                       | `~/.local/bin`                          | `%USERPROFILE%\.local\bin`                   |
| uv tools                   | `~/.local/bin`                                       | `~/.local/bin`                          | `%USERPROFILE%\.local\bin`                   |
| Poetry applications        | `~/Library/Application Support/pypoetry/venv/bin`    | `~/.local/bin`                          | `%APPDATA%\Python\Scripts`                   |
| Ruby gems                  | `~/.gem/ruby/<version>/bin`                          | `~/.local/share/gem/ruby/<version>/bin` | `%USERPROFILE%\gem\bin`                      |
| Composer global binaries   | `~/.composer/vendor/bin`                             | `~/.config/composer/vendor/bin`         | `%APPDATA%\Composer\vendor\bin`              |
| PHP local binaries (PHIVE) | `~/.phive/phars`                                     | `~/.phive/phars`                        | `%USERPROFILE%\.phive\phars`                 |
| PowerShell user modules    | `~/Documents/PowerShell/Modules`                     | `~/.local/share/powershell/Modules`     | `%USERPROFILE%\Documents\PowerShell\Modules` |
| PowerShell user scripts    | `~/Library/Application Support/Microsoft/PowerShell` | `~/.local/bin`                          | `%USERPROFILE%\Documents\PowerShell\Scripts` |
| Helm plugins               | `~/.local/share/helm/plugins`                        | `~/.local/share/helm/plugins`           | `%APPDATA%\helm\plugins`                     |
| kubectl krew plugins       | `~/.krew/bin`                                        | `~/.krew/bin`                           | `%USERPROFILE%\.krew\bin`                    |
| GitHub CLI extensions      | `~/.local/share/gh/extensions`                       | `~/.local/share/gh/extensions`          | `%USERPROFILE%\.local\share\gh\extensions`   |
| Terraform plugins          | `~/.terraform.d/plugins`                             | `~/.terraform.d/plugins`                | `%APPDATA%\terraform.d\plugins`              |
| AWS CLI v2 plugins         | `~/.aws/cli`                                         | `~/.aws/cli`                            | `%USERPROFILE%\.aws\cli`                     |