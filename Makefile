dev-dotnet:
	cd dotnet && dotnet build

dev-typescript:
	cd typescript && npm install -g bun && bun install

run-dotnet:
	cd dotnet && dotnet run

run-typescript:
	cd typescript && bun index.ts