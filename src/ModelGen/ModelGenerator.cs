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

        var definitions = root.GetProperty("definitions");

        foreach (JsonProperty definition in definitions.EnumerateObject())
        {
            var name = definition.Name;

            if (definition.Value.TryGetProperty("items", out var itemsElement))
            {
                var itemProperties = itemsElement.GetProperty("properties");
                List<string> itemParameters = [];

                foreach (JsonProperty itemProperty in itemProperties.EnumerateObject())
                {
                    var itemPropertyName = FieldNameMapper.Transform(itemProperty.Name);
                    var itemPropertyType = FieldTypeMapper.Transform(itemProperty.Value);

                    itemParameters.Add($"{itemPropertyType}? {itemPropertyName}");
                }

                var itemParameterList = string.Join(", ", itemParameters);
                sb.Append("public class ")
                    .Append(name)
                    .Append(" : System.Collections.Generic.List<")
                    .Append(name)
                    .Append(".ItemModel>\n");
                sb.Append(
                    System.Globalization.CultureInfo.InvariantCulture,
                    $"{{\n    public record ItemModel({itemParameterList});\n}}"
                );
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
