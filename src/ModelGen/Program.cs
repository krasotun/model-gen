using ModelGen;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: model-gen <swagger.json>");
    return 1;
}
var swaggerJson = File.ReadAllText(args[0]);

string modelsCode;

try
{
    modelsCode = ModelGenerator.Generate(swaggerJson);
}
catch (InvalidDataException exception)
{
    Console.Error.WriteLine($"Error: {exception.Message}");
    return 1;
}

var outputPath = Path.Combine("Models.cs");

File.WriteAllText(outputPath, modelsCode + Environment.NewLine);

return 0;
