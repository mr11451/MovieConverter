using System;
using System.Collections.Generic;

namespace MovieConverter.Utils
{
    public class H265NalParser : INalParser
    {
        // NALユニットの開始コード（0x000001または0x00000001）
        private static readonly byte[] StartCode3 = new byte[] { 0x00, 0x00, 0x01 };
        private static readonly byte[] StartCode4 = new byte[] { 0x00, 0x00, 0x00, 0x01 };

        /// <summary>
        /// バイト列からIDRフレーム(nal_unit_type==19,20)のNALユニットを抽出
        /// </summary>
        /// <param name="data">バイト配列</param>
        /// <param name="length">有効長</param>
        /// <returns>IDR NALユニット列挙</returns>
        public IEnumerable<byte[]> ExtractIdrNals(byte[] data, int length)
        {
            int pos = 0;
            while (pos < length - 6)
            {
                int start = FindStartCode(data, pos, length, out int startCodeLen);
                if (start < 0) break;
                int next = FindStartCode(data, start + startCodeLen, length, out _);
                int nalStart = start + startCodeLen;
                int nalEnd = (next >= 0) ? next : length;
                if (nalStart + 1 < nalEnd)
                {
                    // H.265のNALヘッダは2バイト目の下位6bit
                    byte nalHeader1 = data[nalStart];
                    byte nalHeader2 = data[nalStart + 1];
                    int nalUnitType = (nalHeader1 & 0x7E) >> 1;
                    if (nalUnitType == 19 || nalUnitType == 20) // IDR_W_RADL, IDR_N_LP
                    {
                        int nalLen = nalEnd - start;
                        var nal = new byte[nalLen];
                        Array.Copy(data, start, nal, 0, nalLen);
                        yield return nal;
                    }
                }
                pos = (next >= 0) ? next : length;
            }
        }

        /// <summary>
        /// NALユニットの開始コード(0x000001または0x00000001)を検索
        /// </summary>
        /// <param name="data">バイト配列</param>
        /// <param name="offset">検索開始位置</param>
        /// <param name="length">有効長</param>
        /// <param name="startCodeLen">見つかった開始コードの長さ</param>
        /// <returns>開始コードのインデックス。見つからなければ-1</returns>
        private static int FindStartCode(byte[] data, int offset, int length, out int startCodeLen)
        {
            for (int i = offset; i < length - 3; i++)
            {
                if (data[i] == 0x00 && data[i + 1] == 0x00)
                {
                    if (data[i + 2] == 0x01)
                    {
                        startCodeLen = 3;
                        return i;
                    }
                    else if (i < length - 4 && data[i + 2] == 0x00 && data[i + 3] == 0x01)
                    {
                        startCodeLen = 4;
                        return i;
                    }
                }
            }
            startCodeLen = 0;
            return -1;
        }
    }
}
