namespace MovieConverter.Controllers
{
    /// <summary>
    /// 動画フレーム抽出サービスのインターフェース
    /// </summary>
    public interface IStreamService
    {
        IAsyncEnumerable<byte[]> VideoFrameEnumerator(string videoUrl, bool idrOnly, string codec);
    }
}