.PHONY: install build test format test-watch format-check check run pack

install:
	dotnet restore
	dotnet tool restore

build:
	dotnet build

test:
	dotnet test

test-watch:
	dotnet watch test --project tests/ModelGen.Tests

format:
	dotnet csharpier format src tests

format-check:
	dotnet csharpier check src tests

check: format-check build test

run:
	dotnet run --project src/ModelGen -- $(if $(SWAGGER),"$(SWAGGER)")

pack:
	dotnet pack src/ModelGen -o artifacts/packages

