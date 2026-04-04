using cli;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using TestHost;



/* serilog の設定 */
//設定ファイル読み込み
IConfiguration config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory) // アプリのディレクトリを基準パスに設定
    .AddJsonFile("appsettings.json")  // 設定ソース(1): JSONファイル
    .Build();

//  読み込んだ設定ファイルを元に設定
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(config)
    .CreateLogger();



/* Host を作成 */
HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Logging.ClearProviders(); // 既存のプロバイダをクリア
builder.Logging.AddSerilog(dispose: true); //ILogger<T>でSerilogが使えるようにDIに登録（Log.Loggerの設定を使用）

/* 設定読み込み */
//IOptions<DbSettings> で登録
builder.Services.Configure<DbSettings>(builder.Configuration.GetSection("DbSettings"));


/* サービス登録 */
builder.Services.AddTransient<ItemShop>();
builder.Services.AddHostedService<DBCon>(sp => sp.GetRequiredService<DBCon>());
builder.Services.AddScoped<DBCon>();

/* ホストをビルドして実行 */
IHost host = builder.Build();


DBCon dbCon = host.Services.GetRequiredService<DBCon>();
ItemShop itemShop = host.Services.GetRequiredService<ItemShop>();


// StartAsync はあくまでも各サービスの処理を開始するメソッドなので、各サービスの処理自体の完了を待つわけではない。
await host.StartAsync();

itemShop.BuyItem("testUser", "testItem");


Console.WriteLine("終了します");




