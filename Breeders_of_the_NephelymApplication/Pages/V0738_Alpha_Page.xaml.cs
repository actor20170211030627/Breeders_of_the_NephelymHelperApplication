using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Breeders_of_the_NephelymHelperApplication.Utils;
using MessageBox = System.Windows.MessageBox;

namespace Breeders_of_the_NephelymHelperApplication.Pages {
    
    public partial class V0738_Alpha_Page : Page {
        
        //进程是否打开
        private bool _isProcOpen = false;
        //修改器是否激活
        private bool _isTRainerOpen = true;
        //冻结闪亮(Shiny)💰
        private bool isFreezeShiny = false;
        //冻结五角星⭐️
        private bool isFreezeStar = false;
        //是否取消冻结所有
        private bool isUnfreezeAll = true;


        private DispatcherTimer _dispatcherTimer;

        public V0738_Alpha_Page() {
            InitializeComponent();
            
            this.Loaded += MyPage_Loaded;  // 订阅Loaded事件
            this.Unloaded += MyPage_Unloaded;  // 订阅Unloaded事件
            
            InitializeTimer();
            InitializeMouseKeyHook();

            //闪亮(Shiny)💰
            MemoryDllUtils.BindToUI<int>(TRainerV0738_AlphaHelper.Shiny, delegate(string s) {
                // 使用 Dispatcher 切换到 UI 线程
                Dispatcher.Invoke(() => {
                    this.TB_Shiny.Text = s;
                });
            });
            //五角星⭐️Star
            MemoryDllUtils.BindToUI<int>(TRainerV0738_AlphaHelper.Star, delegate(string s) {
                Dispatcher.Invoke(() => {
                    this.TB_Star.Text = s;
                });
            });
            //人物等级
            MemoryDllUtils.BindToUI<int>(TRainerV0738_AlphaHelper.Level, delegate(string s) {
                Dispatcher.Invoke(() => {
                    this.TB_Level.Text = s;
                });
            });
            //力量💪
            MemoryDllUtils.BindToUI<int>(TRainerV0738_AlphaHelper.Strength, delegate(string s) {
                Dispatcher.Invoke(() => {
                    this.TB_Strength.Text = s;
                });
            });
            //生育力
            MemoryDllUtils.BindToUI<int>(TRainerV0738_AlphaHelper.Fertility, delegate(string s) {
                Dispatcher.Invoke(() => {
                    this.TB_Fertility.Text = s;
                });
            });
            //魅力👄
            MemoryDllUtils.BindToUI<int>(TRainerV0738_AlphaHelper.Allure, delegate(string s) {
                Dispatcher.Invoke(() => {
                    this.TB_Allure.Text = s;
                });
            });
            //意志力
            MemoryDllUtils.BindToUI<int>(TRainerV0738_AlphaHelper.Willpower, delegate(string s) {
                Dispatcher.Invoke(() => {
                    this.TB_Willpower.Text = s;
                });
            });
            //敏捷
            MemoryDllUtils.BindToUI<int>(TRainerV0738_AlphaHelper.Dexterity, delegate(string s) {
                Dispatcher.Invoke(() => {
                    this.TB_Dexterity.Text = s;
                });
            });
        }
        
        private void MyPage_Loaded(object sender, RoutedEventArgs e) {
            Console.WriteLine("页面加载完成 - 在这里初始化数据");
            // 加载数据、绑定事件等
        }

        private void InitializeTimer() {
            // 创建定时器，间隔为 1 秒
            _dispatcherTimer = new DispatcherTimer();
            _dispatcherTimer.Interval = TimeSpan.FromMilliseconds(300.0);
            double lustOld = -1, spiritOld = -1;
            double lustStep = this.Slider_Lust.TickFrequency, spiritStep = this.Slider_Spirit.TickFrequency;
            _dispatcherTimer.Tick += delegate(object sender, EventArgs args) {
                _isProcOpen = MemoryDllUtils.OpenProcess(TRainerV0738_AlphaHelper.ProcessName);
                if (_isProcOpen) {
                    if (!_isTRainerOpen) return;

                    //z轴 ZAxis
                    // float zAxis = MemoryDllUtils.ReadFloat(TRainerV0738_AlphaHelper.ZAxis);
                    // this.TB_ZAxis.Text = ((int) zAxis).ToString();
                    
                    //if先开游戏🎮并已修改, 再重新打开修改器
                    if (lustOld < 0 && spiritOld < 0) {
                        lustOld = TRainerV0738_AlphaHelper.GetLustProgress();
                        spiritOld = TRainerV0738_AlphaHelper.GetSpiritProgress();
                        this.Slider_Lust.Value = lustOld;
                        this.Slider_Spirit.Value = spiritOld;
                        return;
                    }
                    /**
                     * 为什么要在这儿获取值, 而不是在Slider的ValueChanged 事件中获取值呢? 因为Slider在拖动时更新值太快, 但又没有直接办法判断Slider是否正在拖动:
                     * 鼠标🖱️/触摸是否已松开, 键盘⌨️是否结束🔚按下←→
                     * IsMouseCaptureWithin: 鼠标是否在拖动
                     * IsTouchCaptured: 是否触摸调整中
                     * IsKeyboardFocused: 键盘操作「捕获状态」，只能通过「失去焦点」或「延迟」判断, 获取焦点后按←→能调整进度
                     */
                    //欲望
                    double lustProgress = this.Slider_Lust.Value;
                    bool isLustProgressChanged = Math.Abs(lustProgress - lustOld) > lustStep;
                    if (isLustProgressChanged) {
                        TRainerV0738_AlphaHelper.PlayClick();
                        lustOld = lustProgress;
                    }
                    //反正都是死循环, 就不用冻结了
                    TRainerV0738_AlphaHelper.SetLustProgress((float) lustProgress, false, isLustProgressChanged);
                    
                    //精神力
                    double spiritProgress = this.Slider_Spirit.Value;
                    bool isSpiritChanged = Math.Abs(spiritProgress - spiritOld) > spiritStep;
                    if (isSpiritChanged) {
                        TRainerV0738_AlphaHelper.PlayClick();
                        spiritOld = spiritProgress;
                    }
                    //反正都是死循环, 就不用冻结了
                    TRainerV0738_AlphaHelper.SetSpiritProgress((float) spiritProgress, false, isSpiritChanged);
                } else {
                    Console.WriteLine($"openProcessSuccess: {_isProcOpen}");
                    lustOld = spiritOld = 0;
                    //2个Slider归0, 否则重开游戏🎮的时候会判断并设置值
                    this.Slider_Lust.Value = 0.0;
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
            
            TRainerV0738_AlphaHelper.PlayClick();

            if (!(sender is FrameworkElement fe)) return;
            string name = fe.Name;
            
            //激活修改器(TRainer activate)
            if (name == this.Image_TRainer_State.Name) {
                _isTRainerOpen = !_isTRainerOpen;
                Uri uri = TRainerV0738_AlphaHelper.GetSwitchUri(_isTRainerOpen);
                this.Image_TRainer_State.Source = new BitmapImage(uri);
                TRainerV0738_AlphaHelper.PlayActivate(_isTRainerOpen);
                if (!_isTRainerOpen) {
                    UnfreezeAll();
                }
                return;
            }
            //关于
            if (name == this.Btn_About.Name) {
                MessageBox.Show(TRainerV0738_AlphaHelper.StrAbout, "说明(explain):");
                return;
            }

            if (!_isProcOpen) return;
            if (!_isTRainerOpen) return;
            
            //闪亮(Shiny)💰
            if (name == this.Btn_Shiny.Name) {
                TRainerV0738_AlphaHelper.ShinyAdd(1_000);
                return;
            }
            //五角星⭐️
            if (name == this.Btn_Star.Name) {
                TRainerV0738_AlphaHelper.StarAdd(10);
                return;
            }
            //人物等级
            if (name == this.Btn_Level.Name) {
                TRainerV0738_AlphaHelper.LevelAdd(2);
                return;
            }
            //力量💪
            if (name == this.Btn_Strength.Name) {
                TRainerV0738_AlphaHelper.StrengthAdd(2);
                return;
            }
            //生育力
            if (name == this.Btn_Fertility.Name) {
                TRainerV0738_AlphaHelper.FertilityAdd(2);
                return;
            }
            //魅力👄
            if (name == this.Btn_Allure.Name) {
                TRainerV0738_AlphaHelper.AllureAdd(2);
                return;
            }
            //意志力
            if (name == this.Btn_Willpower.Name) {
                TRainerV0738_AlphaHelper.WillpowerAdd(2);
                return;
            }
            //敏捷
            if (name == this.Btn_Dexterity.Name) {
                TRainerV0738_AlphaHelper.DexterityAdd(2);
                return;
            }
            
            //冻结闪亮(Shiny)💰
            if (name == this.Image_Freeze_Shiny.Name) {
                isFreezeShiny = !isFreezeShiny;
                Uri uri = TRainerV0738_AlphaHelper.GetSwitchUri(isFreezeShiny);
                this.Image_Freeze_Shiny.Source = new BitmapImage(uri);
                TRainerV0738_AlphaHelper.FreezeShiny(isFreezeShiny);
                if (isFreezeShiny) {
                    isUnfreezeAll = false;
                }
                return;
            }
            //冻结五角星⭐️
            if (name == this.Image_Freeze_Star.Name) {
                isFreezeStar = !isFreezeStar;
                Uri uri = TRainerV0738_AlphaHelper.GetSwitchUri(isFreezeStar);
                this.Image_Freeze_Star.Source = new BitmapImage(uri);
                TRainerV0738_AlphaHelper.FreezeStar(isFreezeStar);
                if (isFreezeStar) {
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
            TRainerV0738_AlphaHelper.FreezeShiny(false);
            TRainerV0738_AlphaHelper.FreezeStar(false);
            // TRainerV0738_AlphaHelper.SetLustProgress(false);
            // TRainerV0738_AlphaHelper.FreezeSpirit(false);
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