using System.Text.Json;

namespace ModelGen;

public static class FieldTypeMapper
{
    public static FieldType Transform(JsonElement field)
    {
        if (field.TryGetProperty("$ref", out var refElement))
        {
            var refElementValue = refElement.GetString();

            if (refElementValue != null)
            {
                return new RefType(refElementValue);
            }
        }

        var swaggerType = GetStringProperty(field, "type");
        var swaggerFormat = GetStringProperty(field, "format");

        return swaggerType == "array"
            ? GetArrayType(field)
            : GetScalarType(swaggerType, swaggerFormat);
    }

    private static string? GetStringProperty(JsonElement field, string propertyName) =>
        field.TryGetProperty(propertyName, out var propertyElement)
            ? propertyElement.GetString()
            : null;

    private static ScalarType GetScalarType(string? swaggerType, string? swaggerFormat) =>
        swaggerType switch
        {
            "string" when swaggerFormat == "date-time" => new ScalarType("DateTimeOffset"),
            "string" => new ScalarType("string"),
            "number" when swaggerFormat == "integer" => new ScalarType("int"),
            "number" => new ScalarType("double"),
            "integer" => new ScalarType("int"),
            "object" => new ScalarType("object"),

            _ => throw new NotSupportedException($"Unsupported type '{swaggerType}'"),
        };

    private static ArrayType GetArrayType(JsonElement field)
    {
        var itemsElement = field.GetProperty("items");
        var itemType = GetItemType(itemsElement);

        return new ArrayType(itemType);
    }

    private static FieldType GetItemType(JsonElement itemsElement)
    {
        if (itemsElement.TryGetProperty("$ref", out var refElement))
        {
            var refElementValue = refElement.GetString();

            if (refElementValue != null)
            {
                RefType refType = new(refElementValue);
                return refType;
            }
        }

        var itemsSwaggerType = GetStringProperty(itemsElement, "type");
        var itemsSwaggerFormat = GetStringProperty(itemsElement, "format");

        return GetScalarType(itemsSwaggerType, itemsSwaggerFormat);
    }
}
