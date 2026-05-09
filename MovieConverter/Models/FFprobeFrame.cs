using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MovieConverter.Models
{
    /// <summary>
    /// ffprobeのフレーム情報を表すクラス
    /// </summary>
    public class FFprobeFrame
    {
        /// <summary>フレームタイプ</summary>
        [JsonPropertyName("pict_type")]
        public string? PictType { get; set; }

        /// <summary>キーフレームかどうか</summary>
        [JsonPropertyName("key_frame")]
        public int KeyFrame { get; set; }

        /// <summary>PTS時刻</summary>
        [JsonPropertyName("pkt_pts_time")]
        public string? PktPtsTime { get; set; }
    }

    /// <summary>
    /// ffprobeのフレームリスト結果
    /// </summary>
    public class FFprobeFramesResult
    {
        /// <summary>フレーム情報リスト</summary>
        [JsonPropertyName("frames")]
        public List<FFprobeFrame>? Frames { get; set; }
    }
}
