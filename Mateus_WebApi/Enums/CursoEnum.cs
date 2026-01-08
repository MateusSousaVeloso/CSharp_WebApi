using System.Text.Json.Serialization;

namespace Mateus_WebApi.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum CursoEnum
    {
        DS,
        Administração,
        Mecatrônica,
        Eletrônica,
    }
}
