ARGS ?= copaster

run:
	dotnet run -- $(ARGS)

install:
	dotnet pack -c Release
	dotnet tool install --global --source ./bin/Release Copaster.Folders.LocalTools.Cli --allow-downgrade

install-from-nuget:
	dotnet tool install --global Copaster.Folders.LocalTools.Cli

uninstall:
	dotnet tool uninstall --global Copaster.Folders.LocalTools.Cli

reinstall:
	make uninstall || true
	make install