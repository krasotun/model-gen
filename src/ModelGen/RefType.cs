namespace ModelGen;

public class RefType(string refPath) : FieldType
{
    private readonly string _schemaName = refPath.Split('/')[^1];

    public override string ToCsharp() => _schemaName;
}
