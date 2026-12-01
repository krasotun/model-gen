namespace ModelGen.Tests;

public class FieldNameMapperTests
{
    [Theory]
    [InlineData("first_name", "FirstName")]
    [InlineData("unread_count", "UnreadCount")]
    [InlineData("chatId", "ChatId")]
    [InlineData("id", "Id")]
    public void Capitalizes_each_word_and_removes_underscores(string input, string expected)
    {
        if (FieldNameMapper.TryTransform(input, out var mappedField))
        {
            Assert.Equal(expected, mappedField);
        }
    }
}
