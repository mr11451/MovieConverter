// 必要な名前空間のインポート
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace MovieConverter.Controllers
{
    /// <summary>
    /// 動画ストリームをMJPEGとして配信するAPIコントローラー
    /// </summary>
    /// <remarks>
    /// DI経由でサービスを受け取るコンストラクタ
    /// </remarks>
    [ApiController]
    [Route("api/[controller]")]
    public class StreamController(IStreamService streamService) : ControllerBase
    {
        private readonly IStreamService _streamService = streamService;

        [HttpGet("mjpeg")]
        public async Task<IActionResult> Mjpeg(
            [FromQuery] string videoUrl,
            [FromQuery] bool idrOnly = false,
            [FromQuery] string codec = "")
        {
            if (string.IsNullOrWhiteSpace(codec) || (!codec.Equals("H264", StringComparison.CurrentCultureIgnoreCase) && !codec.Equals("H265", StringComparison.CurrentCultureIgnoreCase)))
            {
                return BadRequest("codecパラメータには 'H264' または 'H265' を指定してください。");
            }
            Response.ContentType = "multipart/x-mixed-replace; boundary=frame";

            // DIで受け取ったサービスを利用
            await foreach (var jpegBytes in _streamService.VideoFrameEnumerator(videoUrl, idrOnly, codec.ToUpper()))
            {
                if (jpegBytes != null)
                {
                    await Response.Body.WriteAsync(System.Text.Encoding.ASCII.GetBytes("--frame\r\n"));
                    await Response.Body.WriteAsync(System.Text.Encoding.ASCII.GetBytes("Content-Type: image/jpeg\r\n\r\n"));
                    await Response.Body.WriteAsync(jpegBytes);
                    await Response.Body.WriteAsync(System.Text.Encoding.ASCII.GetBytes("\r\n"));
                    await Response.Body.FlushAsync();
                }
            }
            return new EmptyResult();
        }

        // 内部処理はStreamServiceに移動
    }
}
