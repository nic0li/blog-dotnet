using System.Text.Json.Serialization;

namespace Blog.Enums;

public enum UserRole
{
    [JsonStringEnumMemberName("USER")]
    User,

    [JsonStringEnumMemberName("ADMIN")]
    Admin
}