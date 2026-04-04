using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Breeders_of_the_NephelymHelperApplication.Utils;

namespace Breeders_of_the_NephelymHelperApplication.Pages {
    public partial class MainPage : Page {

        //BOTN_Testing_0738A_Windows_x64_DX11\Radiant\Binaries\Win64\Radiant-Win64-Shipping.exe
        private const string Md5_V0738_Alpha = "d1ae45c17f70b0ad79c41b7c67e6d3c6";
        //Breeders_of_the_Nephelym_Early_762_1_Windows_x64_DX11\OBF\Binaries\Win64\OBF-Win64-Shipping.exe
        private const string Md5_V0762_1     = "b2f4c0edd0bf920230ff7c79433a42eb";

        private readonly Frame _contentFrame;
        private readonly DispatcherTimer _dispatcherTimer;
        
        public MainPage(Frame contentFrame) {
            InitializeComponent();
            this._contentFrame = contentFrame;
            
            this.Loaded += MyPage_Loaded;  // 订阅Loaded事件
            this.Unloaded += MyPage_Unloaded;  // 订阅Unloaded事件

            _dispatcherTimer = new DispatcherTimer();
            _dispatcherTimer.Interval = TimeSpan.FromMilliseconds(600.0);
            _dispatcherTimer.Tick += delegate(object sender, EventArgs args) {
                string processPath = ProcessUtils.GetProcessPath(TRainerV0738_AlphaHelper.ProcessName);
                if (processPath == null) {
                    processPath = ProcessUtils.GetProcessPath(TRainerV0762_1Helper.ProcessName);
                }
                if (processPath == null) return;
                //计算文件的MD5值
                string md5Hash = Md5Utils.CalculateFileMd5(processPath);
                Console.WriteLine($"文件路径：{processPath}\nMD5值：{md5Hash}");
                if (md5Hash == null) return;

                switch (md5Hash) {
                    case Md5_V0738_Alpha:
                        Go2V0738_Alpha();
                        break;
                    case Md5_V0762_1:
                        Go2V0762_1();
                        break;
                    default:
                        MessageBoxUtils.NewMessageBox("你当前版本游戏, 修改器还没做, 请加Q群206483634反馈\nThe trainer is not yet support with your current game version!")
                            .SetCaption("修改器提示(Trainer tips)")
                            .SetIcon(MessageBoxImage.Error)
                            .Show();
                        break;
                }
            };
            _dispatcherTimer.Start();
        }

        private void Go2V0738_Alpha() {
            _contentFrame.Navigate(new V0738_Alpha_Page());
            //手动清理历史记录
            _contentFrame.NavigationService.RemoveBackEntry();
        }

        private void Go2V0762_1() {
            _contentFrame.Navigate(new V0762_1_Page());
            //手动清理历史记录
            _contentFrame.NavigationService.RemoveBackEntry();
        }

        private void OnVersionSelectClick(object sender, RoutedEventArgs routedEventArgs) {
            if (!(sender is Button button)) return;
            string name = button.Name;
            
            if (name == this.Btn_Version_0738_Alpha.Name) {
                Go2V0738_Alpha();
                return;
            }
            if (name == this.Btn_Version_0762_1.Name) {
                Go2V0762_1();
                return;
            }
        }


        private void MyPage_Loaded(object sender, RoutedEventArgs e) {
            Console.WriteLine("页面加载完成 - 在这里初始化数据");
            // 加载数据、绑定事件等
        }

        // 页面卸载时执行 - 这是主要的方法
        private void MyPage_Unloaded(object sender, RoutedEventArgs e) {
            Console.WriteLine("页面卸载 - 在这里清理资源");
            //停止定时器
            _dispatcherTimer.Stop();
            // _dispatcherTimer.Tick -= ;
        }
    }
}