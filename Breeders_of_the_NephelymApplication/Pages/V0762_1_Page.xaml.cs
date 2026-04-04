using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Breeders_of_the_NephelymHelperApplication.Utils;

namespace Breeders_of_the_NephelymHelperApplication.Pages {
    public partial class V0762_1_Page : Page {
        
        //进程是否打开
        private bool _isProcOpen = false;
        //修改器是否激活
        private bool _isTRainerOpen = true;
        //冻结闪亮(Shiny)💰
        private bool isFreezeShiny = false;
        //冻结五角星⭐️
        private bool isFreezeStar = false;
        //冻结欲望
        private bool isFreezeLust = false;
        //是否取消冻结所有
        private bool isUnfreezeAll = true;


        private DispatcherTimer _dispatcherTimer;

        public V0762_1_Page() {
            InitializeComponent();
            
            this.Loaded += MyPage_Loaded;  // 订阅Loaded事件
            this.Unloaded += MyPage_Unloaded;  // 订阅Unloaded事件
            
            InitializeTimer();
            InitializeMouseKeyHook();

            //闪亮(Shiny)💰
            MemoryDllUtils.BindToUI<int>(TRainerV0762_1Helper.Shiny, delegate(string s) {
                // 使用 Dispatcher 切换到 UI 线程
                Dispatcher.Invoke(() => {
                    this.TB_Shiny.Text = s;
                });
            });
            //五角星⭐️Star
            MemoryDllUtils.BindToUI<int>(TRainerV0762_1Helper.Star, delegate(string s) {
                Dispatcher.Invoke(() => {
                    this.TB_Star.Text = s;
                });
            });
            //人物等级
            MemoryDllUtils.BindToUI<int>(TRainerV0762_1Helper.Level, delegate(string s) {
                Dispatcher.Invoke(() => {
                    this.TB_Level.Text = s;
                });
            });
            //力量💪
            // MemoryDllUtils.BindToUI<int>(TRainerV0762_1Helper.Strength, delegate(string s) {
            //     Dispatcher.Invoke(() => {
            //         this.TB_Strength.Text = s;
            //     });
            // });
            //性欲
            MemoryDllUtils.BindToUI<int>(TRainerV0762_1Helper.Libido, delegate(string s) {
                Dispatcher.Invoke(() => {
                    this.TB_Libido.Text = s;
                });
            });
            //生育力
            MemoryDllUtils.BindToUI<int>(TRainerV0762_1Helper.Fertility, delegate(string s) {
                Dispatcher.Invoke(() => {
                    this.TB_Fertility.Text = s;
                });
            });
            //资质
            MemoryDllUtils.BindToUI<int>(TRainerV0762_1Helper.Aptitude, delegate(string s) {
                Dispatcher.Invoke(() => {
                    this.TB_Aptitude.Text = s;
                });
            });
            // //魅力👄
            // MemoryDllUtils.BindToUI<int>(TRainerV0762_1Helper.Allure, delegate(string s) {
            //     Dispatcher.Invoke(() => {
            //         this.TB_Allure.Text = s;
            //     });
            // });
            // //意志力
            // MemoryDllUtils.BindToUI<int>(TRainerV0762_1Helper.Willpower, delegate(string s) {
            //     Dispatcher.Invoke(() => {
            //         this.TB_Willpower.Text = s;
            //     });
            // });
            // //敏捷
            // MemoryDllUtils.BindToUI<int>(TRainerV0762_1Helper.Dexterity, delegate(string s) {
            //     Dispatcher.Invoke(() => {
            //         this.TB_Dexterity.Text = s;
            //     });
            // });
        }
        
        private void MyPage_Loaded(object sender, RoutedEventArgs e) {
            Console.WriteLine("页面加载完成 - 在这里初始化数据");
            // 加载数据、绑定事件等
        }

        private void InitializeTimer() {
            // 创建定时器，间隔为 1 秒
            _dispatcherTimer = new DispatcherTimer();
            _dispatcherTimer.Interval = TimeSpan.FromMilliseconds(300.0);
            double /*lustOld = -1,*/ spiritOld = -1;
            double /*lustStep = this.Slider_Lust.TickFrequency,*/ spiritStep = this.Slider_Spirit.TickFrequency;
            _dispatcherTimer.Tick += delegate(object sender, EventArgs args) {
                _isProcOpen = MemoryDllUtils.OpenProcess(TRainerV0762_1Helper.ProcessName);
                if (_isProcOpen) {
                    if (!_isTRainerOpen) return;

                    //z轴 ZAxis
                    // float zAxis = MemoryDllUtils.ReadFloat(TRainerV0762_1Helper.ZAxis);
                    // this.TB_ZAxis.Text = ((int) zAxis).ToString();
                    
                    //if先开游戏🎮并已修改, 再重新打开修改器
                    // if (lustOld < 0 && spiritOld < 0) {
                    //     lustOld = TRainerV0762_1Helper.GetLustProgress();
                    //     spiritOld = TRainerV0762_1Helper.GetSpiritProgress();
                    //     this.Slider_Lust.Value = lustOld;
                    //     this.Slider_Spirit.Value = spiritOld;
                    //     return;
                    // }
                    /**
                     * 为什么要在这儿获取值, 而不是在Slider的ValueChanged 事件中获取值呢? 因为Slider在拖动时更新值太快, 但又没有直接办法判断Slider是否正在拖动:
                     * 鼠标🖱️/触摸是否已松开, 键盘⌨️是否结束🔚按下←→
                     * IsMouseCaptureWithin: 鼠标是否在拖动
                     * IsTouchCaptured: 是否触摸调整中
                     * IsKeyboardFocused: 键盘操作「捕获状态」，只能通过「失去焦点」或「延迟」判断, 获取焦点后按←→能调整进度
                     */
                    //欲望
                    // double lustProgress = this.Slider_Lust.Value;
                    // bool isLustProgressChanged = Math.Abs(lustProgress - lustOld) > lustStep;
                    // if (isLustProgressChanged) {
                    //     TRainerV0762_1Helper.PlayClick();
                    //     lustOld = lustProgress;
                    // }
                    // //反正都是死循环, 就不用冻结了
                    // TRainerV0762_1Helper.SetLustProgress((float) lustProgress, false, isLustProgressChanged);
                    
                    //精神力
                    double spiritProgress = this.Slider_Spirit.Value;
                    bool isSpiritChanged = Math.Abs(spiritProgress - spiritOld) > spiritStep;
                    if (isSpiritChanged) {
                        TRainerV0762_1Helper.PlayClick();
                        spiritOld = spiritProgress;
                    }
                    //反正都是死循环, 就不用冻结了
                    TRainerV0762_1Helper.SetSpiritProgress((float) spiritProgress, false, isSpiritChanged);
                } else {
                    Console.WriteLine($"openProcessSuccess: {_isProcOpen}");
                    /*lustOld =*/ spiritOld = 0;
                    //2个Slider归0, 否则重开游戏🎮的时候会判断并设置值
                    // this.Slider_Lust.Value = 0.0;
                    this.Slider_Spirit.Value = 0.0;
                    UnfreezeAll();
                }

                this.Border_Running.Visibility = _isProcOpen ? Visibility.Visible : Visibility.Collapsed;
                this.Border_Stopped.Visibility = _isProcOpen ? Visibility.Collapsed : Visibility.Visible;
            };
            _dispatcherTimer.Start();
        }

        /// <summary>
        /// 初始化键盘鼠标hook
        /// </summary>
        private void InitializeMouseKeyHook() {
        }
        

        private void Btn_OnClick(object sender, RoutedEventArgs e) {
            
            TRainerV0762_1Helper.PlayClick();

            if (!(sender is FrameworkElement fe)) return;
            string name = fe.Name;
            
            //激活修改器(TRainer activate)
            if (name == this.Image_TRainer_State.Name) {
                _isTRainerOpen = !_isTRainerOpen;
                Uri uri = TRainerV0762_1Helper.GetSwitchUri(_isTRainerOpen);
                this.Image_TRainer_State.Source = new BitmapImage(uri);
                TRainerV0762_1Helper.PlayActivate(_isTRainerOpen);
                if (!_isTRainerOpen) {
                    UnfreezeAll();
                }
                return;
            }
            //关于
            if (name == this.Btn_About.Name) {
                MessageBox.Show(TRainerV0762_1Helper.StrAbout, "说明(explain):");
                return;
            }

            if (!_isProcOpen) return;
            if (!_isTRainerOpen) return;
            
            //闪亮(Shiny)💰
            if (name == this.Btn_Shiny.Name) {
                TRainerV0762_1Helper.ShinyAdd(1_000);
                return;
            }
            //五角星⭐️
            if (name == this.Btn_Star.Name) {
                TRainerV0762_1Helper.StarAdd(10);
                return;
            }
            //人物等级
            if (name == this.Btn_Level.Name) {
                TRainerV0762_1Helper.LevelAdd(2);
                return;
            }
            //力量💪
            // if (name == this.Btn_Strength.Name) {
            //     TRainerV0762_1Helper.StrengthAdd(2);
            //     return;
            // }
            //性欲
            if (name == this.Btn_Libido.Name) {
                TRainerV0762_1Helper.LibidoAdd(2);
                return;
            }
            //生育力
            if (name == this.Btn_Fertility.Name) {
                TRainerV0762_1Helper.FertilityAdd(2);
                return;
            }
            //资质
            if (name == this.Btn_Aptitude.Name) {
                TRainerV0762_1Helper.AptitudeAdd(2);
                return;
            }
            // //魅力👄
            // if (name == this.Btn_Allure.Name) {
            //     TRainerV0762_1Helper.AllureAdd(2);
            //     return;
            // }
            // //意志力
            // if (name == this.Btn_Willpower.Name) {
            //     TRainerV0762_1Helper.WillpowerAdd(2);
            //     return;
            // }
            // //敏捷
            // if (name == this.Btn_Dexterity.Name) {
            //     TRainerV0762_1Helper.DexterityAdd(2);
            //     return;
            // }

            //冻结闪亮(Shiny)💰
            if (name == this.Image_Freeze_Shiny.Name) {
                isFreezeShiny = !isFreezeShiny;
                Uri uri = TRainerV0762_1Helper.GetSwitchUri(isFreezeShiny);
                this.Image_Freeze_Shiny.Source = new BitmapImage(uri);
                TRainerV0762_1Helper.FreezeShiny(isFreezeShiny);
                if (isFreezeShiny) {
                    isUnfreezeAll = false;
                }
                return;
            }
            //冻结五角星⭐️
            if (name == this.Image_Freeze_Star.Name) {
                isFreezeStar = !isFreezeStar;
                Uri uri = TRainerV0762_1Helper.GetSwitchUri(isFreezeStar);
                this.Image_Freeze_Star.Source = new BitmapImage(uri);
                TRainerV0762_1Helper.FreezeStar(isFreezeStar);
                if (isFreezeStar) {
                    isUnfreezeAll = false;
                }
                return;
            }
            //冻结五角星⭐️
            if (name == this.Image_Freeze_Lust.Name) {
                isFreezeLust = !isFreezeLust;
                Uri uri = TRainerV0762_1Helper.GetSwitchUri(isFreezeLust);
                this.Image_Freeze_Lust.Source = new BitmapImage(uri);
                TRainerV0762_1Helper.SetLustProgress(0, isFreezeLust, true);
                if (isFreezeLust) {
                    isUnfreezeAll = false;
                }
                return;
            }
        }


        /// <summary>
        /// 取消所有冻结
        /// </summary>
        private void UnfreezeAll() {
            if (isUnfreezeAll) return;
            TRainerV0762_1Helper.FreezeShiny(false);
            TRainerV0762_1Helper.FreezeStar(false);
            TRainerV0762_1Helper.SetLustProgress(0, false, false);
            // TRainerV0762_1Helper.FreezeSpirit(false);
            isUnfreezeAll = true;
        }
        
        // 页面卸载时执行 - 这是主要的方法
        private void MyPage_Unloaded(object sender, RoutedEventArgs e) {
            Console.WriteLine("页面卸载 - 在这里清理资源");
            
            //停止定时器
            _dispatcherTimer.Stop();
            // _dispatcherTimer.Tick -= ;
            MemoryDllUtils.CloseProcess();
        }
    }
}