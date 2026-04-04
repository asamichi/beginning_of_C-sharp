using cli;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;


namespace TestHost
{
    internal class DBCon : BackgroundService
    {
        DbSettings _dbSettings;
        ILogger _logger;
        public DBCon(IOptions<DbSettings> options, ILogger<DBCon> logger)
        {
            _dbSettings = options.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("次の文字列で接続を開始します。{ConStr}", _dbSettings.ConnectionString);
            _logger.LogInformation("取得を完了しました。");
            await Task.CompletedTask;
        }
    }
}
