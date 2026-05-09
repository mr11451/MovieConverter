using System;

using System.Diagnostics;

namespace MovieConverter.Utils
{
    public static class FfmpegChecker
    {
        /// <summary>
        /// ffmpeg.exeが存在するかチェックし、存在しなければ例外をスローします。
        /// </summary>
        public static void CheckFfmpegExists()
        {
            try
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "ffmpeg",
                        Arguments = "-version",
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };
                process.Start();
                process.WaitForExit(2000);
                if (process.ExitCode != 0)
                {
                    ShowErrorAndExit("ffmpegが正しく動作しません。パスやインストール状況を確認してください。");
                }
            }
            catch (Exception)
            {
                ShowErrorAndExit("ffmpegが見つかりません。公式サイト(https://ffmpeg.org/download.html)からインストールし、パスを通してください。");
            }
        }

        /// <summary>
        /// エラーメッセージを表示し、アプリケーションを終了します。
        /// </summary>
        /// <param name="message">表示するエラーメッセージ</param>
        private static void ShowErrorAndExit(string message)
        {
            Console.Error.WriteLine($"[ffmpegエラー] {message}");
            Environment.Exit(1);
        }
    }
}
