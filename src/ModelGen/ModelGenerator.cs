using System.Text;
using System.Text.Json;

namespace ModelGen;

public static class ModelGenerator
{
    public static string Generate(string swaggerJson)
    {
        using var doc = JsonDocument.Parse(swaggerJson);
        JsonElement root = doc.RootElement;

        var sb = new StringBuilder();

        sb.Append("public record ");

        var definitions = root.GetProperty("definitions");

        foreach (JsonProperty definition in definitions.EnumerateObject())
        {
            var name = definition.Name;
            var properties = definition.Value.GetProperty("properties");

            var requiredNames = new HashSet<string>();

            if (definition.Value.TryGetProperty("required", out var requiredElementData))
            {
                foreach (var el in requiredElementData.EnumerateArray())
                {
                    requiredNames.Add(el.GetString() ?? "");
                }
            }

            sb.Append(name).Append('(');

            List<string> props = [];
            List<string> nestedDeclarations = [];

            foreach (JsonProperty property in properties.EnumerateObject())
            {
                var propertyName = property.Name;
                var csharpName = FieldNameMapper.Transform(propertyName);
                string? qualifiedTypeName = null;

                if (property.Value.TryGetProperty("properties", out var internalPropertiesData))
                {
                    List<string> childParams = [];
                    var nestedTypeName = $"{csharpName}Model";
                    qualifiedTypeName = $"{name}.{nestedTypeName}";

                    foreach (var child in internalPropertiesData.EnumerateObject())
                    {
                        var childType = FieldTypeMapper.Transform(child.Value);
                        var childName = FieldNameMapper.Transform(child.Name);

                        childParams.Add($"{childType}? {childName}");
                    }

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

                var csharpType = qualifiedTypeName ?? FieldTypeMapper.Transform(property.Value);
                var nullableSuffix = requiredNames.Contains(propertyName) ? "" : "?";

                props.Add($"{jsonNameAttribute}{csharpType}{nullableSuffix} {csharpName}");
            }

            sb.Append(string.Join(", ", props))
                .Append(')')
                .Append(nestedDeclarations.Count == 0 ? ';' : "\n{\n");

            foreach (var nestedDeclaration in nestedDeclarations)
            {
                sb.Append("    ").Append(nestedDeclaration).Append('\n');
            }

            sb.Append(nestedDeclarations.Count > 0 ? "}" : "");
        }

        return sb.ToString();
    }
}
