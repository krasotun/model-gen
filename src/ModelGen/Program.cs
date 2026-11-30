using ModelGen;

var swaggerJson = File.ReadAllText("tests/ModelGen.Tests/Fixtures/sign-in-request.json");
var modelsCode = ModelGenerator.Generate(swaggerJson);

var outputPath = Path.Combine("Models.cs");

File.WriteAllText(outputPath, modelsCode + Environment.NewLine);
