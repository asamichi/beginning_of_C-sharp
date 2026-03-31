using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace hello
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            //Button_Hello_World.Content = get_msg("first_msg");
            Button_Hello_World.Content = MsgManagement.get_msg("first_msg");

        }

        private int _Button_HelloWorld_Click_cnt = 0;
        private void Button_HelloWorld_Click(object sender, RoutedEventArgs e)
        {
            const int max_click_num = 10;
            _Button_HelloWorld_Click_cnt++;
            if (_Button_HelloWorld_Click_cnt > max_click_num)
            {
                //Button_Hello_World.Content = get_msg("final_msg");
                Button_Hello_World.Content = MsgManagement.get_msg("final_msg");
                return;
            }

            //string hello_msg = get_msg("hello_msg");
            string hello_msg = MsgManagement.get_msg("hello_msg");
            if (Button_Hello_World.Content?.ToString() == hello_msg)
            {
                //Button_Hello_World.Content = get_msg("first_msg");
                Button_Hello_World.Content = MsgManagement.get_msg("first_msg");
                return;
            }
            Button_Hello_World.Content = hello_msg;
        }

        //private const string _lang_mode = "ja";
        //private const string _lang_mode = "en";

        //msg[メッセージ id]で呼び出し。

        //C#は下記のような雰囲気では書けない
        //Dictionary<string, Dictionary<string,string>> msg = new Dictionary<string, Dictionary<string,string>>();
        //msg["hellow_msg"] = {
        //        ja: "Hello World! もう一回押すと元に戻るよ。",
        //        en: "test"
        //        };

        //}

        //private readonly Dictionary<string, Dictionary<string, string>> _msg = new()
        //{
        //    ["hello_msg"] = new(){
        //        { "ja", "Hello World! もう一回押すと元に戻るよ。" },
        //        { "en","Hello World! Press it again to return the previous word"}
        //    },

        //    ["first_msg"] = new(){
        //        {"ja","Hello World を表示" },
        //        {"en","show Hello World" }
        //    },

        //    ["final_msg"] = new(){
        //        {"ja","これ以上押しても何も変化は無いよ！" },
        //        {"en","Pressing the button any further won't yield any results." }
        //    },
        //};
        //private string get_msg(string msg_id) {
        //    return _msg.GetValueOrDefault(msg_id)?.GetValueOrDefault(_lang_mode) ?? "想定されない ID を指定してメッセージが取得されました。";
        //}
    }



    public static class MsgManagement
    {

        public enum Lang {Ja,En};
        //https://learn.microsoft.com/ja-jp/dotnet/csharp/language-reference/builtin-types/record

        public record MsgRecord {
            public required string Ja { get; init; }
            public required string En { get; init; }
        };


        public static  Lang _lang_mode = Lang.Ja;
        //private const string _lang_mode = "en";

        //msg[メッセージ id]で呼び出し。

        //C#は下記のような雰囲気では書けない
        //Dictionary<string, Dictionary<string,string>> msg = new Dictionary<string, Dictionary<string,string>>();
        //msg["hellow_msg"] = {
        //        ja: "Hello World! もう一回押すと元に戻るよ。",
        //        en: "test"
        //        };

        //}

        private static readonly Dictionary<string, MsgRecord> _msg = new()
        {
            ["hello_msg"] = new MsgRecord { Ja = "Hello World! もう一回押すと元に戻るよ。", En = "Hello World! Press it again to return the previous word" },
            ["first_msg"] = new MsgRecord { Ja = "Hello World を表示", En = "show Hello World" },
            ["final_msg"] = new MsgRecord { Ja = "これ以上押しても何も変化は無いよ！", En = "Pressing the button any further won't yield any results." },
        };

       
        public static string get_msg(string msg_id)
        {
            if(_msg.ContainsKey(msg_id) == false)
            {
                return "想定されない ID を指定してメッセージが取得されました。";
            }

            switch (_lang_mode)
            {
                case Lang.Ja:
                    return _msg[msg_id].Ja;
                case Lang.En:
                    return _msg[msg_id].En;
                default:
                    return "想定されていない言語が指定されています。";
            }
        }

    }
}