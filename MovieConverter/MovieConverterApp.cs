using MovieConverter.Utils;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MovieConverter
{
    public class MovieConverterApp
    {
        /// <summary>
        /// Webアプリケーションの起動・初期化処理
        /// </summary>
        /// <param name="args">コマンドライン引数</param>
        public void Run(string[] args)
        {
            // ffmpegの存在チェック（起動時に一度だけ実行）
            FfmpegChecker.CheckFfmpegExists();

            var builder = WebApplication.CreateBuilder(args);

            // サービスの登録
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            // StreamServiceをDI登録
            builder.Services.AddScoped<MovieConverter.Controllers.IStreamService, MovieConverter.Controllers.StreamService>();

            var app = builder.Build();

            // HTTPリクエストパイプラインの構成
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
