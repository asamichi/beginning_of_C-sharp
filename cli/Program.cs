
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Configuration;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using cli;
using Serilog;
using System.IO;


Console.WriteLine("Hello, World!");



// ? を入れると null　を許容すると明示
string str;

//ユーザー入力
//str = Console.ReadLine();
str = "3a22";
int i;
bool result = int.TryParse(str, out i);
if (result == true)
{
    Console.WriteLine($"入力した値は {i} です。{{\"エスケープのテスト\"}}\n改行は\\n");

}
else
{
    Console.WriteLine("str は数値に変換できない内容でした。");

}


line();
Console.WriteLine($@"値は{str}です。{{""エスケープは2回繰り返す。""}}
こっちのやり方なら改行もできるし、SQL とか書く時も人間に読みやすそう。");

line();

i = 100;

Console.WriteLine($@"これは数字の {i} です。");

line();

Test test = new Test();

test.Num = -100;

Console.WriteLine(test.Num);

line();


CharacterImage CI = new CharacterImage("reimu");

ReqClass num1 = new ReqClass { num = 100 };
ConstClass num2 = new ConstClass(100);


line();


List<int> list = new List<int>();

for (i = 0; i < 100; i++)
{
    list.Add(i);
}

foreach (int j in list)
{
    Console.WriteLine(list[j]);
}


line();

Dictionary<string, Dictionary<string, string>> Character = new Dictionary<string, Dictionary<string, string>>();
Character["senshi"] = new Dictionary<string, string>()
{
    {"team1","name1" },
    {"team2","name2" }
};

if (Character.ContainsKey("senshi"))
{
    Console.WriteLine("戦士が職業のキャラクターは存在します");
}

foreach (KeyValuePair<string, Dictionary<string, string>> j in Character)
{
    Console.WriteLine($@"職業名：{j.Key}");
    foreach (KeyValuePair<string, string> k in j.Value)
    {
        Console.WriteLine($@"チーム：{k.Key}　キャラクター名：{k.Value}");

    }
}


line();
int loadValue = 1;
using (var cancellationTokenSource = new CancellationTokenSource())
{

    Console.WriteLine("非同期処理を開始します。キャンセルを希望する場合は e を入力してください。");
    Task targetTask = GetAssetList(cancellationTokenSource.Token); //.Token の方はキャンセルをする役目では無い
    Task checkCancel = MonitorUserCancel(cancellationTokenSource); //こちらはキャンセルをする役目を担う

    await targetTask;

    cancellationTokenSource.Cancel();
    await checkCancel;

    Console.WriteLine("一連の処理を終了します。");
}

line();


string text = @"E:\Downloads\GIMPPortable";

Console.WriteLine(Regex.IsMatch(text, @"^[A-Z]:\\([^\\]+\\)*[^\\]+$"));
//Console.WriteLine(Regex.IsMatch("Test", "[A-Z]");



line();
//string basePath = @"C:\Users\crowf\Desktop";
//string currentDir = Directory.GetCurrentDirectory();

////C:\Users\crowf\source\repos\beginning_of_C-sharp\cli\bin\Debug\net10.0
//Console.WriteLine(currentDir);

////"C:\Users\crowf\source\repos\beginning_of_C-sharp\cli\bin\Debug\net10.0\newDir"
//Directory.CreateDirectory("newDir");

//string dirInput = Console.ReadLine();
//switch (dirInput)
//{
//    case "delete": 
//        Directory.Delete("newDir");
//        break;
//    case "move":
//        Directory.Move("newDir", "moveDir");
//        break;
//    default: 
//        Console.Write("対応しない文字列でした。");
//        break;

//}


string basePath = @"C:\Users\crowf\Desktop\test";
DirectoryInfo di = new DirectoryInfo(basePath);

//basePath のディレクトリ作成
//存在確認は下記で出来る。既にあるディレクトリに Create してもエラー等は無い模様。中のファイルも無事
if(di.Exists == false)
{
    Console.WriteLine("ディレクトリを作成します");
    //ディレクトリ作成
    di.Create();
}



Console.WriteLine("終了します");


//string filePath = @"C:\Users\crowf\Desktop\test.txt";


//Console.WriteLine("まとめて読み込む");
//Console.WriteLine(File.ReadAllText(filePath));


//line();
//Console.WriteLine("各行を読み込んで配列に入れる");
//foreach(string readLine in File.ReadAllLines(filePath))
//{
//    Console.WriteLine(readLine);
//}


//line();

//Console.WriteLine("遅延読み込み。必要になった時に読み込む。途中で処理を中断する等すると、そこまでしかメモリには読まれていない");
//foreach(string readLine in File.ReadLines(filePath))
//{
//    Console.WriteLine(readLine);
//    break;
//}


//line();
//string writeText1 = "上書き書き込みのテスト用";
//File.WriteAllText(filePath, writeText1);
//Console.WriteLine(File.ReadAllText(filePath));

//line();
//string[] writeText2 = { "カラム定義", "row1", "row2" };
//File.WriteAllLines(filePath, writeText2);
//Console.WriteLine(File.ReadAllText(filePath));

//line();
//string writeText3 = "追記のテスト";
//File.AppendAllText(filePath, writeText3);
//Console.WriteLine(File.ReadAllText(filePath));





//using StreamReader reader1 = new StreamReader(filePath);

//string? readLine;

//Console.WriteLine(File.Exists(filePath));

//Console.WriteLine("1行ずつ");
//while((readLine = reader1.ReadLine()) != null)
//{
//    Console.WriteLine(readLine);
//}

//Console.WriteLine("まとめて");
//using StreamReader reader2 = new StreamReader(filePath);
//string allLine = reader2.ReadToEnd();
//Console.WriteLine(allLine);

////閉じないとスコープ閉じてない = ファイル握ってるのでエラーになる
//reader1.Dispose();
//reader2.Dispose();

//using StreamWriter writer1 = new StreamWriter(filePath, append:true);
//writer1.WriteLine("追記のテスト");



line();

// LoggerFactoryを作成（コンソール出力を設定）
using var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddConsole();  // コンソールへの出力を追加
    builder.SetMinimumLevel(LogLevel.Debug);  // Debugレベル以上を出力
});

// ロガーを取得
var logger = loggerFactory.CreateLogger<Program>();

// ※ <Program> は「どのクラスから出力されたログか」を示すカテゴリ名になります。
//   LoggerFactory.CreateLogger<T>() とすると、
//   ログには T のクラス名が自動的に含まれます。

//// 各レベルでログを出力
//logger.LogTrace("これはTraceです（表示されない）");
//logger.LogDebug("これはDebugです");
//logger.LogInformation("これはInformationです");
//logger.LogWarning("これはWarningです");
//logger.LogError("これはErrorです");


//int userId = 12345;
//string itemName = "Test";

////$@ は使わないこと！テキスト形式だとわからないが、json 形式の時に userId,itemName がそれぞれどのような値だったかが合わせて記録されるため、分析時に有用。
//logger.LogInformation("ユーザー {userId} が、アイテム：{itemName} を購入しました。", userId, itemName);


// 実際には DI コンテナと併用することが通常
var services = new ServiceCollection();

//services.AddLogging(builder =>
//{
//    builder.AddConsole();
//    builder.SetMinimumLevel(LogLevel.Debug);
//});


//// Serilogの設定（この設定がDIで注入される全てのILogger<T>に引き継がれる）
//Log.Logger = new LoggerConfiguration()
//    .MinimumLevel.Information()  // Informationレベル以上を出力
//    .Enrich.WithMachineName()  // ログにマシン名を追加
//    .WriteTo.Console(outputTemplate:
//        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
//    .WriteTo.File("logs/app-.log",
//        rollingInterval: RollingInterval.Day,  // 日付ごとにファイルを分割
//        outputTemplate:
//        "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] [Machine: {MachineName}] {Message:lj}{NewLine}{Exception}")
//    .CreateLogger();


//設定ファイル読み込み
IConfiguration config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory) // アプリのディレクトリを基準パスに設定
    .AddJsonFile("appsettings.json")  // 設定ソース(1): JSONファイル
    .Build();

//  読み込んだ設定ファイルを元に設定
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(config)
    .CreateLogger();


//// ILogger<T>でSerilogが使えるようにDIに登録（Log.Loggerの設定を使用）
services.AddLogging(builder =>
{
    //Dispose:trueでサービスプロバイダDispose時にSerilogもDispose
    builder.AddSerilog(dispose: true);
});




services.AddTransient<ItemShop>();

using var provider = services.BuildServiceProvider();

var Shop = provider.GetRequiredService<ItemShop>();

Shop.BuyItem("777", "テストアイテム");







void ShowString(string[] str)
{
    for(int i = 0;i < str.Length; i++)
    {
        Console.WriteLine(str[i]);
    }
}


async Task GetAssetList(CancellationToken cancellationToken){
    try
    {
        List<Task> tasks = new List<Task>();
        Console.WriteLine("アセットの一覧を取得中です...");
        for (int i = 0;i < 1; i++)
        {
            loadValue += 1000;
            tasks.Add(LoadImage(cancellationToken,i));
        }

        await Task.WhenAll(tasks);

        Console.WriteLine("アセットの一覧取得が完了しました。");
    }
    catch (OperationCanceledException) //キャンセルされた時
    {
        Console.WriteLine("アセット取得処理がキャンセルされました。");
    }
    catch(Exception e)
    {
        Console.WriteLine($@"アセット取得処理中にエラーが発生しました：{e.Message}");
    }

}


async Task LoadImage(CancellationToken cancellationToken,int i)
{
    //今回はダミーで適当に delay
    int localLoadValue = loadValue;
    Console.WriteLine($@"localLoadValue = {localLoadValue}");

    int split = 10;

    //for (int j = 0; j < split; j++)
    //{
    //    await Task.Delay(localLoadValue / split);
    //    cancellationToken.ThrowIfCancellationRequested();

    //}
    //Console.WriteLine(@$"{i} 番目の画像読み込み完了");
    //return;

    try //try catch を書かない場合、キャンセル時は親のアセット処理側で例外処理に入る
    {
        //今回は変な感じだけど、手動でのキャンセル監視練習のために、重い処理を1000分割して合間で監視する形にする
        for (int j = 0; j < split; j++)
        {
            await Task.Delay(localLoadValue / split);
            cancellationToken.ThrowIfCancellationRequested();

        }
    }
    catch (OperationCanceledException) //キャンセルされた時
    {
        Console.WriteLine($@"{i} 番目の画像読み込みをキャンセルしました");
        throw; //ここで throw して例外を再送しないと、親のアセット処理は正常に完了した扱いになる
    }
    catch (Exception e)
    {
        Console.WriteLine($@"アセット取得処理中にエラーが発生しました：{e.Message}");
        return;
    }
    //await Task.Delay(loadValue);
    Console.WriteLine(@$"{i} 番目の画像読み込み完了");
    return ;
}

static async Task MonitorUserCancel(CancellationTokenSource cancellationTokenSource)
{
    while (!cancellationTokenSource.Token.IsCancellationRequested)
    {
        if (Console.KeyAvailable)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            if(char.ToLower(key.KeyChar) == 'e')
            {
                cancellationTokenSource.Cancel();
                Console.WriteLine("キャンセル要求を受け付け、処理を停止しました。");
                break;
            }
        }
        await Task.Delay(100);
    }
    Console.WriteLine("キャンセル操作の監視を終了します");
}



void line()
{
    Console.WriteLine("==========");
    return;
}

class Test
{
    private int num;

    public int Num
    {
        get { return num; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("num : 負の数が指定されたため、0をセットします。");
                num = 0;
                return;
            }
            num = value;
        }
    }

}






class Character
{

    public  string Name{ get; init; }
    public Character(string name)
    {
        this.Name = name;
    }

}

class CharacterImage : Character
{
    public string? FilePath
    {
        get;
        set;
    }
    public CharacterImage(string name) : base(name)
    {
    }

}





class ReqClass
{
    public required int num{ get; set; }
}


class ConstClass
{
    public int num { get; set; }
    public ConstClass(int num)
    {
        this.num = num;
    }
}

