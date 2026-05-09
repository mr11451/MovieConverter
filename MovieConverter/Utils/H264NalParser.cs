using System;
using System.Collections.Generic;

namespace MovieConverter.Utils
{
    public class H264NalParser : INalParser
    {
        // NALユニットの開始コード（0x000001または0x00000001）
        private static readonly byte[] StartCode3 = [0x00, 0x00, 0x01];
        private static readonly byte[] StartCode4 = [0x00, 0x00, 0x00, 0x01];

        /// <summary>
        /// バイト列からIDRフレーム(nal_unit_type==5)のNALユニットを抽出
        /// </summary>
        /// <param name="data">バイト配列</param>
        /// <param name="length">有効長</param>
        /// <returns>IDR NALユニット列挙</returns>
        public IEnumerable<byte[]> ExtractIdrNals(byte[] data, int length)
        {
            int pos = 0;
            while (pos < length - 4)
            {
                int start = FindStartCode(data, pos, length, out int startCodeLen);
                if (start < 0) break;
                int next = FindStartCode(data, start + startCodeLen, length, out _);
                int nalStart = start + startCodeLen;
                int nalEnd = (next >= 0) ? next : length;
                if (nalStart < nalEnd)
                {
                    byte nalHeader = data[nalStart];
                    int nalUnitType = nalHeader & 0x1F;
                    if (nalUnitType == 5) // IDR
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
