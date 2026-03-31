using System.ComponentModel;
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

using System.Runtime.CompilerServices; // CallerMemberNameに必要


namespace bind
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        MsgClass result = new MsgClass();

        public MainWindow()
        {
            InitializeComponent();

            //MsgClass result = new MsgClass();
            TestGrid.DataContext = result;
        }

        private void BtnClick(object sender, RoutedEventArgs e)
        {
            result.Msg += "a";
        }
    };


    public class MsgClass : INotifyPropertyChanged
    {

        private String _msg;

        public String Msg
        {
            get => _msg;
            set
            {
                //変更が無い場合にはパフォーマンスを考慮して変更処理を実施しない。データバインディングの場合には通常より set 負荷が高いため。
                if(_msg == value)
                {
                    return;
                }
                _msg = value;
                //プロパティの変更をUI側に通知
                OnPropertyChanged();
            }
        }

        
        
        public  MsgClass()
        {
            _msg = "Test";
        }

        //プロパティ変更時に呼び出す関数を指定
        public event PropertyChangedEventHandler? PropertyChanged;

        // 記述簡易化のための関数
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}