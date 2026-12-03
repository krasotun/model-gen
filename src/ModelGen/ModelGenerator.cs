using System.Text;
using System.Text.Json;

namespace ModelGen;

public static class ModelGenerator
{
    public static string Generate(string swaggerJson)
    {
        using var doc = JsonDocument.Parse(swaggerJson);
        JsonElement root = doc.RootElement;

        if (!root.TryGetProperty("definitions", out var definitionsElement))
        {
            throw new InvalidDataException("Swagger file is missing 'definitions'.");
        }

        var declarations = new List<string>();

        var definitions = definitionsElement.EnumerateObject().Where(IsSupportedDefinition);

        foreach (JsonProperty definition in definitions)
        {
            var sb = new StringBuilder();
            var name = definition.Name;

            if (definition.Value.TryGetProperty("items", out var itemsElement))
            {
                var itemProperties = itemsElement.GetProperty("properties");

                declarations.Add(BuildItemDeclaration(name, itemProperties));
                continue;
            }

            var properties = definition.Value.GetProperty("properties");

            var requiredNames = new HashSet<string>();

            if (definition.Value.TryGetProperty("required", out var requiredElementData))
            {
                foreach (var el in requiredElementData.EnumerateArray())
                {
                    requiredNames.Add(el.GetString() ?? "");
                }
            }
            sb.Append("public record ");
            sb.Append(name).Append('(');

            var (parameters, nestedDeclarations) = BuildParameters(name, properties, requiredNames);

            sb.Append(string.Join(", ", parameters))
                .Append(')')
                .Append(nestedDeclarations.Count == 0 ? ';' : "\n{\n");

            foreach (var nestedDeclaration in nestedDeclarations)
            {
                sb.Append("    ").Append(nestedDeclaration).Append('\n');
            }

            sb.Append(nestedDeclarations.Count > 0 ? "}" : "");

            declarations.Add(sb.ToString());
        }

        return string.Join("\n\n", declarations);
    }

    private static bool IsSupportedDefinition(JsonProperty definition)
    {
        var schema = definition.Value.TryGetProperty("items", out var itemSchema)
            ? itemSchema
            : definition.Value;

        if (!HasUnsupportedField(definition.Name, schema.GetProperty("properties")))
        {
            return true;
        }

        Console.Error.WriteLine($"Warning: skipped model '{definition.Name}'");
        return false;
    }

    private static bool HasUnsupportedField(string modelName, JsonElement fields) =>
        fields
            .EnumerateObject()
            .Any(property =>
                !FieldNameMapper.TryTransform(property.Name, out var csharpName)
                || csharpName == modelName
            );

    private static string BuildItemDeclaration(string modelName, JsonElement itemProperties)
    {
        var itemParameters = BuildItemParameters(itemProperties);
        var itemParameterList = string.Join(", ", itemParameters);

        var sb = new StringBuilder();
        sb.Append("public class ")
            .Append(modelName)
            .Append(" : System.Collections.Generic.List<")
            .Append(modelName)
            .Append(".ItemModel>\n");
        sb.Append(
            System.Globalization.CultureInfo.InvariantCulture,
            $"{{\n    public record ItemModel({itemParameterList});\n}}"
        );

        return sb.ToString();
    }

    private static List<string> BuildItemParameters(JsonElement itemProperties)
    {
        return
        [
            .. itemProperties
                .EnumerateObject()
                .Select(itemProperty =>
                {
                    FieldNameMapper.TryTransform(itemProperty.Name, out var itemPropertyName);
                    var itemPropertyType = FieldTypeMapper.Transform(itemProperty.Value).ToCsharp();

                    return $"{itemPropertyType}? {itemPropertyName}";
                }),
        ];
    }

    private static (List<string> Parameters, List<string> NestedDeclarations) BuildParameters(
        string modelName,
        JsonElement properties,
        HashSet<string> requiredNames
    )
    {
        List<string> parameters = [];
        List<string> nestedDeclarations = [];

        foreach (JsonProperty property in properties.EnumerateObject())
        {
            var propertyName = property.Name;
            FieldNameMapper.TryTransform(propertyName, out var csharpName);

            string? qualifiedTypeName = null;

            if (property.Value.TryGetProperty("properties", out var internalPropertiesData))
            {
                var childParams = BuildItemParameters(internalPropertiesData);
                var nestedTypeName = $"{csharpName}Model";
                qualifiedTypeName = $"{modelName}.{nestedTypeName}";

                var nestedDeclaration =
                    $"public record {nestedTypeName}({string.Join(", ", childParams)});";

                nestedDeclarations.Add(nestedDeclaration);
            }

            var jsonNameAttribute = "";

            if (propertyName.Contains('_'))
            {
                jsonNameAttribute =
                    $"[property: System.Text.Json.Serialization.JsonPropertyName(\"{propertyName}\")] ";
            }

            var csharpType = qualifiedTypeName
                ?? FieldTypeMapper.Transform(property.Value).ToCsharp();
            var nullableSuffix = requiredNames.Contains(propertyName) ? "" : "?";

            parameters.Add($"{jsonNameAttribute}{csharpType}{nullableSuffix} {csharpName}");
        }

        return (parameters, nestedDeclarations);
    }
}
