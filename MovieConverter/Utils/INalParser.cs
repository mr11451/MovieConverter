using System.Collections.Generic;

namespace MovieConverter.Utils
{
    /// <summary>
    /// NALユニット抽出用インターフェース
    /// </summary>
    public interface INalParser
    {
        /// <summary>
        /// バイト列からIDRフレームのNALユニットを抽出
        /// </summary>
        /// <param name="data">バイト配列</param>
        /// <param name="length">有効長</param>
        /// <returns>IDR NALユニット列挙</returns>
        IEnumerable<byte[]> ExtractIdrNals(byte[] data, int length);
    }
}
