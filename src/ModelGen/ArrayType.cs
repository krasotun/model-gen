namespace ModelGen;

public class ArrayType(FieldType fieldType) : FieldType
{
    public override string ToCsharp() => fieldType.ToCsharp() + "[]";
}
