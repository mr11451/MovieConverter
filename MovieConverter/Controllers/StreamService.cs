using System.Collections.Generic;
using System.Diagnostics;

namespace MovieConverter.Controllers
{
    /// <summary>
    /// 動画フレームの抽出・変換処理を担当するサービスクラス
    /// </summary>
    public class StreamService : IStreamService
    {
        /// <summary>
        /// コーデック名とffmpeg用フォーマット・NALパーサのマッピング
        /// </summary>
        private static readonly Dictionary<string, (string ffmpegFormat, MovieConverter.Utils.INalParser parser)> CodecMap =
            new(System.StringComparer.OrdinalIgnoreCase)
            {
                { "H264", ("h264", new MovieConverter.Utils.H264NalParser()) },
                { "H265", ("hevc", new MovieConverter.Utils.H265NalParser()) }
            };

        /// <summary>
        /// 指定動画からJPEGフレームを非同期で列挙する
        /// </summary>
        /// <param name="videoUrl">動画ファイルのURL</param>
        /// <param name="idrOnly">IDRフレームのみ抽出するか</param>
        /// <param name="codec">コーデック種別</param>
        /// <returns>JPEGバイト配列の非同期列挙</returns>
        public async IAsyncEnumerable<byte[]> VideoFrameEnumerator(string videoUrl, bool idrOnly, string codec)
        {
            var ffmpegPath = "ffmpeg";

            if (idrOnly && CodecMap.TryGetValue(codec, out (string ffmpegFormat, MovieConverter.Utils.INalParser parser) value))
            {
                var (ffmpegFormat, parser) = value;
                var psi = new ProcessStartInfo
                {
                    FileName = ffmpegPath,
                    Arguments = $"-i \"{videoUrl}\" -c:v copy -f {ffmpegFormat} -",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(psi);
                if (process == null) yield break;

                var output = process.StandardOutput.BaseStream;
                var buffer = new byte[1024 * 1024];
                int bytesRead;

                while ((bytesRead = await output.ReadAsync(buffer)) > 0)
                {
                    foreach (var idrNal in parser.ExtractIdrNals(buffer, bytesRead) ?? [])
                    {
                        // メモリ内でffmpegにNALユニットを渡してJPEG化
                        var jpegPsi = new ProcessStartInfo
                        {
                            FileName = ffmpegPath,
                            Arguments = $"-f {ffmpegFormat} -i pipe:0 -frames:v 1 -f image2pipe -vcodec mjpeg -",
                            RedirectStandardInput = true,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            UseShellExecute = false,
                            CreateNoWindow = true
                        };

                        using var jpegProc = Process.Start(jpegPsi);
                        if (jpegProc == null) continue;

                        await jpegProc.StandardInput.BaseStream.WriteAsync(idrNal);
                        jpegProc.StandardInput.Close();

                        var jpegBuffer = new byte[1024 * 1024];
                        int jpegBytes = await jpegProc.StandardOutput.BaseStream.ReadAsync(jpegBuffer);
                        if (jpegBytes > 0)
                        {
                            int start = System.Array.IndexOf(jpegBuffer, (byte)0xFF, 0, jpegBytes - 1);
                            while (start >= 0 && start < jpegBytes - 1)
                            {
                                if (jpegBuffer[start] == 0xFF && jpegBuffer[start + 1] == 0xD8)
                                {
                                    int end = System.Array.IndexOf(jpegBuffer, (byte)0xFF, start + 2, jpegBytes - (start + 2));
                                    while (end >= 0 && end < jpegBytes - 1)
                                    {
                                        if (jpegBuffer[end] == 0xFF && jpegBuffer[end + 1] == 0xD9)
                                        {
                                            int length = end + 2 - start;
                                            var jpeg = new byte[length];
                                            System.Array.Copy(jpegBuffer, start, jpeg, 0, length);
                                            yield return jpeg;
                                            break;
                                        }
                                        end = System.Array.IndexOf(jpegBuffer, (byte)0xFF, end + 1, jpegBytes - (end + 1));
                                    }
                                }
                                start = System.Array.IndexOf(jpegBuffer, (byte)0xFF, start + 1, jpegBytes - (start + 1));
                            }
                        }
                        await jpegProc.WaitForExitAsync();
                    }
                }
                await process.WaitForExitAsync();
            }
            else
            {
                // 通常のIフレーム抽出
                string args;
                if (idrOnly)
                {
                    args = $"-i \"{videoUrl}\" -vf select='eq(pict_type,PICT_TYPE_I)' -vsync vfr -f image2pipe -vcodec mjpeg -";
                }
                else
                {
                    args = $"-i \"{videoUrl}\" -f image2pipe -vcodec mjpeg -";
                }

                var psi = new ProcessStartInfo
                {
                    FileName = ffmpegPath,
                    Arguments = args,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(psi);
                if (process == null) yield break;

                var output = process.StandardOutput.BaseStream;
                var buffer = new byte[1024 * 1024];
                while (true)
                {
                    int bytesRead = await output.ReadAsync(buffer);
                    if (bytesRead == 0) break;
                    int start = System.Array.IndexOf(buffer, (byte)0xFF, 0, bytesRead - 1);
                    while (start >= 0 && start < bytesRead - 1)
                    {
                        if (buffer[start] == 0xFF && buffer[start + 1] == 0xD8) // SOI
                        {
                            int end = System.Array.IndexOf(buffer, (byte)0xFF, start + 2, bytesRead - (start + 2));
                            while (end >= 0 && end < bytesRead - 1)
                            {
                                if (buffer[end] == 0xFF && buffer[end + 1] == 0xD9) // EOI
                                {
                                    int length = end + 2 - start;
                                    var jpeg = new byte[length];
                                    System.Array.Copy(buffer, start, jpeg, 0, length);
                                    yield return jpeg;
                                    start = System.Array.IndexOf(buffer, (byte)0xFF, end + 2, bytesRead - (end + 2));
                                    break;
                                }
                                end = System.Array.IndexOf(buffer, (byte)0xFF, end + 1, bytesRead - (end + 1));
                            }
                        }
                        start = System.Array.IndexOf(buffer, (byte)0xFF, start + 1, bytesRead - (start + 1));
                    }
                }
                await process.WaitForExitAsync();
            }
        }
    }
}
