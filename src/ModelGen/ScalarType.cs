namespace ModelGen;

public class ScalarType(string csharpName) : FieldType
{
    public override string ToCsharp() => csharpName;
}
