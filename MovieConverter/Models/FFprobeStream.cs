using System.Text.Json.Serialization;

namespace MovieConverter.Models
{
    /// <summary>
    /// ffprobeのストリーム情報を表すクラス
    /// </summary>
    public class FFprobeStream
    {
        /// <summary>コーデック名</summary>
        [JsonPropertyName("codec_name")]
        public string? CodecName { get; set; }
    }

    /// <summary>
    /// ffprobeのストリームリスト結果
    /// </summary>
    public class FFprobeStreamsResult
    {
        /// <summary>ストリーム情報配列</summary>
        [JsonPropertyName("streams")]
        public FFprobeStream[]? Streams { get; set; }
    }
}
