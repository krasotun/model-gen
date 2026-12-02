public record UserResponse(
    int Id,
    [property: System.Text.Json.Serialization.JsonPropertyName("first_name")] string FirstName,
    [property: System.Text.Json.Serialization.JsonPropertyName("second_name")] string SecondName,
    [property: System.Text.Json.Serialization.JsonPropertyName("display_name")] string DisplayName,
    string Login,
    string Email,
    string Phone,
    string Avatar
);

public record SignUpRequest(
    [property: System.Text.Json.Serialization.JsonPropertyName("first_name")] string FirstName,
    [property: System.Text.Json.Serialization.JsonPropertyName("second_name")] string SecondName,
    string Login,
    string Email,
    string Password,
    string Phone
);

public record SignInRequest(string Login, string Password);

public record SignUpResponse(double Id);

public record CreateChatRequest(string Title);

public record CreateChatResponse(double Id);

public record UsersRequest(int[] Users, int ChatId);

public record ChatsResponse(
    int Id,
    string Title,
    string Avatar,
    [property: System.Text.Json.Serialization.JsonPropertyName("unread_count")] int UnreadCount,
    [property: System.Text.Json.Serialization.JsonPropertyName("last_message")]
        ChatsResponse.LastMessageModel LastMessage
)
{
    public record LastMessageModel(UserResponse? User, string? Time, string? Content);
}

public record ChatDeleteRequest(int ChatId);

public record ChatDeleteResponse(int UserId, ChatsResponse Result);

public record ChatArchiveRequest(int ChatId);

public record ChatArchiveResponse(int UserId, ChatsResponse Result);

public record ChatsMessagesTokenResponse(string Token);

public record UnreadCountResponse(
    [property: System.Text.Json.Serialization.JsonPropertyName("unread_count")] int UnreadCount
);

public record LeaderboardNewLeaderRequest(object Data, string RatingFieldName, string? TeamName);

public record LeaderboardRequest(string RatingFieldName, int Cursor, int Limit);

public record OauthSignInRequest(
    string Code,
    [property: System.Text.Json.Serialization.JsonPropertyName("redirect_uri")] string RedirectUri
);

public record HttpErrorBody(string Reason);

public record UserUpdateRequest(
    [property: System.Text.Json.Serialization.JsonPropertyName("first_name")] string? FirstName,
    [property: System.Text.Json.Serialization.JsonPropertyName("second_name")] string? SecondName,
    [property: System.Text.Json.Serialization.JsonPropertyName("display_name")] string? DisplayName,
    string? Login,
    string? Email,
    string? Phone
);

public record UserRequest(
    [property: System.Text.Json.Serialization.JsonPropertyName("first_name")] string FirstName,
    [property: System.Text.Json.Serialization.JsonPropertyName("second_name")] string SecondName,
    [property: System.Text.Json.Serialization.JsonPropertyName("display_name")] string DisplayName,
    string Login,
    string Email,
    string Phone
);

public record FindUserRequest(string Login);

public record ChangePasswordRequest(string OldPassword, string NewPassword);

public record Resource(
    int Id,
    [property: System.Text.Json.Serialization.JsonPropertyName("user_id")] int UserId,
    string Path,
    string Filename,
    [property: System.Text.Json.Serialization.JsonPropertyName("content_type")] string ContentType,
    [property: System.Text.Json.Serialization.JsonPropertyName("content_size")] int ContentSize,
    [property: System.Text.Json.Serialization.JsonPropertyName("upload_date")]
        DateTimeOffset UploadDate
);

public record ChatMessage(
    int Id,
    [property: System.Text.Json.Serialization.JsonPropertyName("user_id")] int UserId,
    [property: System.Text.Json.Serialization.JsonPropertyName("chat_id")] int ChatId,
    DateTimeOffset Time,
    string Type,
    string Content,
    Resource? File
);

public record ChatUserResponse(
    int Id,
    [property: System.Text.Json.Serialization.JsonPropertyName("first_name")] string FirstName,
    [property: System.Text.Json.Serialization.JsonPropertyName("second_name")] string SecondName,
    [property: System.Text.Json.Serialization.JsonPropertyName("display_name")] string DisplayName,
    string Login,
    string Avatar,
    string Role
);

public record StaticChartRequest(string ChartSize);

public record LiveChartRequest(int Next);

public class ChartSchema : System.Collections.Generic.List<ChartSchema.ItemModel>
{
    public record ItemModel(DateTimeOffset? X, double? Y1, double? Y2);
}

public record StaticChartResponse(ChartSchema? Data);

public record LiveChartResponse(int? Next, ChartSchema? Data);

public record LiveVideoInfoRequest(int Iteration);

public record VideoInfoResponse(int Size);

public record Sticker(int? Id, string? Path);

public record StickerPack(
    string? Title,
    [property: System.Text.Json.Serialization.JsonPropertyName("user_id")] int? UserId,
    string[]? Stickers
);

public record StickerPacksResponse(StickerPack[]? Data);

public record StickersResponse(Sticker[]? Data);
