using System;

namespace Breeders_of_the_NephelymHelperApplication.Utils {
    public static class TRainerV0738_AlphaHelper {
        // public const string ProcessName = "Breeders_of_the_Nephelym";
        //上面那个获取不到值
        public const string ProcessName = "Radiant-Win64-Shipping";
        private const string ModuleName = "Radiant-Win64-Shipping.exe";
        
        //闪亮(Shiny)💰
        public const string Shiny = ModuleName + "+0x03F79510,0x230,0x240,0x0";
        //星星⭐️
        public const string Star  = ModuleName + "+0x03F79510,0x230,0x240,0x4";
        //人物等级
        public const string Level = ModuleName + "+0x03F79500,0x268,0x220,0xBD8";
        
        //欲望透明度(橙条[0, 1])
        private const string Lust_Progress_Transparency = ModuleName + "+0x041D6920,0x190,0x0,0x40,0x44";
        //欲望实际值(橙条, ↑ + 8)
        private const string Lust_Value = ModuleName + "+0x03F79500,0x268,0x220,0xBE0";
        //欲望最大值(橙条, ↑ + 4)
        private const string Lust_Max = ModuleName + "+0x03F79500,0x268,0x220,0xBE4";
        //欲望进度(橙条[0, 1])
        private const string Lust_Progress = ModuleName + "+0x03F79B70,0x3A8,0x3C8,0x2B0";
        
        // 生育力(↑ + 4)
        public const string Fertility = ModuleName + "+0x03F79500,0x268,0x220,0xBE8";
        //力量(↑ + 4)
        public const string Strength = ModuleName + "+0x03F79500,0x268,0x220,0xBEC";
        // 魅力(↑ + 4)
        public const string Allure = ModuleName + "+0x03F79500,0x268,0x220,0xBF0";
        // 意志力(↑ + 4)
        public const string Willpower = ModuleName + "+0x03F79500,0x268,0x220,0xBF4";
        // 敏捷(↑ + 4)
        public const string Dexterity = ModuleName + "+0x03F79500,0x268,0x220,0xBF8";
        
        //Spirit Progress 精神力进度(蓝条[0, 1])
        private const string Spirit_Progress = ModuleName + "+0x03F79B70,0x3B0,0x3E0,0x640";
        //Spirit Value 精神力实际值(蓝条)
        private const string Spirit_Value    = ModuleName + "+0x03F794D8,0x688";
        //Spirit Max 精神力最大值?(蓝条, ↑ + 4)
        private const string Spirit_Max      = ModuleName + "+0x03F794D8,0x68C";


        private const string YAxis  = ModuleName + "+0x06345BE0,0x16ED0,0x210,0x0,0x260";
        private const string XAxis  = ModuleName + "+0x06345BE0,0x16ED0,0x210,0x0,0x268";
        private const string ZAxis  = ModuleName + "+0x06345BE0,0x16ED0,0x210,0x0,0x270";


        public const string StrAbout = "游戏操作说明:\n" +
                                       "Esc   \t       : 菜单/弹框消失/设置, 可将鼠标移出游戏\n" +
                                       "C     \t       : 穿/脱\n" +
                                       "E     \t       : 对话, 触发\n" +
                                       "G     \t       : 画廊\n" +
                                       "I     \t       : 个人信息\n" +
                                       "Q     \t       : 变身(兽人形态)\n" +
                                       "WSAD  \t       : 前后左右\n" +
                                       "Space \t       : 跳高/对话下一句\n" +
                                       "1     \t       : 穿/脱 衣服\n" +
                                       "2     \t       : 穿/脱 裤子\n" +
                                       "3     \t       : 穿/脱 亵裤(kù)\n" +
                                       "4     \t       : 穿/脱 鞋子\n" +
                                       "Ctrl + WSAD  : 慢走\n" +
                                       "Shift + WSAD: 快跑\n" +
                                       "\n" + 
                                       "1.如果你使用了另外的修改器, 可以和其他修改器混用.\n" +
                                       "2.有问题请在加QQ群反馈: 206483634, (我有空的时候会去看看).\n" +
                                       "3.杀毒软件报毒: 请自己添加进白名单.\n" +
                                       "4.作者 actor2015\n" +
                                       "5.版本 20260404 & v1.1.0\n" +
                                       "\n" +
                                       "Game Operation instructions:\n" +
                                       "Esc   \t       : Menu/Dialog dismiss/Setting, can move the mouse away from the game\n" +
                                       "C     \t       : Toggle Clothing\n" +
                                       "E     \t       : Action\n" +
                                       "G     \t       : Gallery\n" +
                                       "I     \t       : Toggle Utility\n" +
                                       "Q     \t       : Spirit Form\n" +
                                       "WSAD  \t       : Top, Down, Left, Right\n" +
                                       "1     \t       : Toggle Shirt\n" +
                                       "2     \t       : Toggle Pants\n" +
                                       "3     \t       : Toggle Underwear\n" +
                                       "4     \t       : Toggle Boots\n" +
                                       "Ctrl + WSAD  : Walk\n" +
                                       "Shift + WSAD: Run faster\n" +
                                       "\n" +
                                       "1.If you use other trainers, you can use this with others.\n" +
                                       "2.If you have any issues, Pls add QQ group to feedback: 206483634.(I will chat sometimes if i not busy.)\n" +
                                       "3.If the antivirus software reports an error, Pls add this to whitelist.\n" +
                                       "4.Author actor2015\n" +
                                       "5.Version 20260404 & v1.1.0";


        private static readonly System.Media.SoundPlayer SoundPlayer = new System.Media.SoundPlayer();
        //程序集名称: Breeders_of_the_NephelymApplication
        private static readonly string AssemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;

        //是否播放Ang
        public static bool IsPlayAng = true;


        public static void ShinyAdd(int value, string code = Shiny) {
            int shiny = MemoryDllUtils.ReadInt(code);
            //闪亮(Shiny)💰最大值: ???
            bool isSuccess = MemoryDllUtils.WriteInt(code, shiny + value);
            if (isSuccess) {
                PlayAng();
            } else {
                Console.WriteLine($"闪亮(Shiny)💰+{value}失败!");
            }
        }

        public static void StarAdd(int value, string code = Star) {
            int star = MemoryDllUtils.ReadInt(code);
            //五角星⭐️最大值: ???
            bool isSuccess = MemoryDllUtils.WriteInt(code, star + value);
            if (isSuccess) {
                PlayAng();
            } else {
                Console.WriteLine($"五角星⭐️+{value}失败!");
            }
        }

        public static void LevelAdd(int value, string code = Level) {
            int level = MemoryDllUtils.ReadInt(code);
            //最大等级: ???
            bool isSuccess = MemoryDllUtils.WriteInt(code, level + value);
            if (isSuccess) {
                PlayAng();
            } else {
                Console.WriteLine($"等级+{value}失败!");
            }
        }

        public static void StrengthAdd(int value, string code = Strength) {
            int currentValue = MemoryDllUtils.ReadInt(code);
            bool isSuccess = MemoryDllUtils.WriteInt(code, currentValue + value);
            if (isSuccess) {
                PlayAng();
            } else {
                Console.WriteLine($"力量+{value}失败!");
            }
        }

        public static void FertilityAdd(int value, string code = Fertility) {
            int currentValue = MemoryDllUtils.ReadInt(code);
            bool isSuccess = MemoryDllUtils.WriteInt(code, currentValue + value);
            if (isSuccess) {
                PlayAng();
            } else {
                Console.WriteLine($"生育力+{value}失败!");
            }
        }

        public static void AllureAdd(int value, string code = Allure) {
            int currentValue = MemoryDllUtils.ReadInt(code);
            bool isSuccess = MemoryDllUtils.WriteInt(code, currentValue + value);
            if (isSuccess) {
                PlayAng();
            } else {
                Console.WriteLine($"魅力👄+{value}失败!");
            }
        }

        public static void WillpowerAdd(int value, string code = Willpower) {
            int currentValue = MemoryDllUtils.ReadInt(code);
            bool isSuccess = MemoryDllUtils.WriteInt(code, currentValue + value);
            if (isSuccess) {
                PlayAng();
            } else {
                Console.WriteLine($"意志力+{value}失败!");
            }
        }

        public static void DexterityAdd(int value, string code = Dexterity) {
            int currentValue = MemoryDllUtils.ReadInt(code);
            bool isSuccess = MemoryDllUtils.WriteInt(code, currentValue + value);
            if (isSuccess) {
                PlayAng();
            } else {
                Console.WriteLine($"敏捷+{value}失败!");
            }
        }


        public static void ZAxisEdit(bool isUp, int value, string code = ZAxis) {
            float z = MemoryDllUtils.ReadFloat(code);
            bool isSuccess = MemoryDllUtils.WriteFloat(code, isUp ? z + value : z - value);
            if (isSuccess) {
                PlayAng();
            } else {
                Console.WriteLine(isUp ? "高度+5失败!" : "高度-5失败!");
            }
        }

        /// <summary>
        /// 是否冻结闪亮(Shiny)💰
        /// </summary>
        /// <param name="isFreeze"></param>
        public static void FreezeShiny(bool isFreeze, string code = Shiny) {
            if (isFreeze) {
                int value = MemoryDllUtils.ReadInt(code);
                bool isSuccess = MemoryDllUtils.FreezeValue(code, "int", value);
                if (isSuccess) {
                    PlayAng();
                } else {
                    Console.WriteLine("冻结闪亮(Shiny)💰 失败!");
                }
            } else {
                MemoryDllUtils.UnfreezeValue(code);
            }
        }

        /// <summary>
        /// 是否冻结五角星⭐️
        /// </summary>
        /// <param name="isFreeze"></param>
        public static void FreezeStar(bool isFreeze, string code = Star) {
            if (isFreeze) {
                int value = MemoryDllUtils.ReadInt(code);
                bool isSuccess = MemoryDllUtils.FreezeValue(code, "int", value);
                if (isSuccess) {
                    PlayAng();
                } else {
                    Console.WriteLine("冻结五角星⭐️ 失败!");
                }
            } else {
                MemoryDllUtils.UnfreezeValue(code);
            }
        }

        /// <summary>
        /// 获取欲望进度[0, 1]
        /// </summary>
        /// <returns></returns>
        public static float GetLustProgress(string code = Lust_Progress) {
            return MemoryDllUtils.ReadFloat(code);
        }

        /// <summary>
        /// 设置欲望
        /// </summary>
        /// <param name="lustProgress">欲望进度[0, 1]</param>
        /// <param name="isFreeze"></param>
        /// <param name="isPlayAng"></param>
        public static void SetLustProgress(float lustProgress, bool isFreeze, bool isPlayAng,
            string codeLv = Lust_Value, string codeLm = Lust_Max, string codeLp = Lust_Progress,
            string codeLpt = Lust_Progress_Transparency
            ) {
            if (lustProgress > 1) {
                lustProgress = 1;
            } else if (lustProgress < 0) {
                lustProgress = 0;
            }
            int lustMax = MemoryDllUtils.ReadInt(codeLm);
            int lustValue = (int)(lustProgress * lustMax);
            if (isFreeze) {
                bool isSuccess0 = MemoryDllUtils.FreezeValue(codeLp, "float", lustProgress);
                bool isSuccess1 = MemoryDllUtils.FreezeValue(codeLpt, "float", lustProgress);
                bool isSuccess2 = MemoryDllUtils.FreezeValue(codeLv, "int", lustValue);
                if (isSuccess0 && isSuccess1 && isSuccess2) {
                    if (isPlayAng) PlayAng();
                } else {
                    Console.WriteLine("冻结欲望 失败!");
                }
            } else {
                MemoryDllUtils.UnfreezeValue(codeLp);
                MemoryDllUtils.UnfreezeValue(codeLpt);
                MemoryDllUtils.UnfreezeValue(codeLv);
                bool isSuccess0 = MemoryDllUtils.WriteFloat(codeLp, lustProgress);
                bool isSuccess1 = MemoryDllUtils.WriteFloat(codeLpt, lustProgress);
                bool isSuccess2 = MemoryDllUtils.WriteInt(codeLv, lustValue);
                if (isSuccess0 && isSuccess1 && isSuccess2) {
                    if (isPlayAng) PlayAng();
                } else {
                    Console.WriteLine("设置欲望 失败!");
                }
            }
        }

        /// <summary>
        /// 获取精神力进度[0, 1]
        /// </summary>
        /// <returns></returns>
        public static float GetSpiritProgress(string code = Spirit_Progress) {
            return MemoryDllUtils.ReadFloat(code);
        }

        /// <summary>
        /// 设置精神力
        /// </summary>
        /// <param name="spiritProgress">Spirit进度[0, 1]</param>
        /// <param name="isFreeze"></param>
        /// <param name="isPlayAng"></param>
        public static void SetSpiritProgress(float spiritProgress, bool isFreeze, bool isPlayAng,
            string codeSv = Spirit_Value, string codeSm = Spirit_Max, string codeSp = Spirit_Progress) {
            if (spiritProgress > 1) {
                spiritProgress = 1;
            } else if (spiritProgress < 0) {
                spiritProgress = 0;
            }
            int spiritMax = MemoryDllUtils.ReadInt(codeSm);
            int spiritValue = (int)(spiritProgress * spiritMax);
            if (isFreeze) {
                bool isSuccess0 = MemoryDllUtils.FreezeValue(codeSp, "float", spiritProgress);
                bool isSuccess1 = MemoryDllUtils.FreezeValue(codeSv, "int", spiritValue);
                if (isSuccess0 && isSuccess1) {
                    if (isPlayAng) PlayAng();
                } else {
                    Console.WriteLine("冻结精神力 失败!");
                }
            } else {
                MemoryDllUtils.UnfreezeValue(codeSp);
                MemoryDllUtils.UnfreezeValue(codeSv);
                bool isSuccess0 = MemoryDllUtils.WriteFloat(codeSp, spiritProgress);
                bool isSuccess1 = MemoryDllUtils.WriteInt(codeSv, spiritValue);
                if (isSuccess0 && isSuccess1) {
                    if (isPlayAng) PlayAng();
                } else {
                    Console.WriteLine("设置精神力 失败!");
                }
            }
        }


        /// <summary>
        /// 瞬移到坐标
        /// </summary>
        /// <param name="coordinate"></param>
        public static void Teleport(float[] coordinate, string failureStr,
            string codeX = XAxis, string codeY = YAxis, string codeZ = ZAxis) {
            bool isSuccessX = MemoryDllUtils.WriteFloat(codeX, coordinate[0]);
            bool isSuccessY = MemoryDllUtils.WriteFloat(codeY, coordinate[1]);
            bool isSuccessZ = MemoryDllUtils.WriteFloat(codeZ, coordinate[2]);
            if (isSuccessX && isSuccessY && isSuccessZ) {
                PlayAng();
            } else {
                Console.WriteLine(failureStr);
            }
        }


        //播放ang
        public static void PlayAng() {
            // if (!IsPlayAng) return;
            // Uri uri = new Uri("Resources/Medias/ang.wav", UriKind.Relative);
            // SoundPlayerUtils.Stream(SoundPlayer, uri);
            // SoundPlayerUtils.Play(SoundPlayer);
        }

        //播放click
        public static void PlayClick() {
            Uri uri = new Uri($"Resources/Medias/click.wav", UriKind.Relative);
            SoundPlayerUtils.Stream(SoundPlayer, uri);
            SoundPlayerUtils.Play(SoundPlayer);
        }

        //播放activate
        public static void PlayActivate(bool isTRainerOpen) {
            Uri uri = isTRainerOpen ? new Uri($"Resources/Medias/activate.wav", UriKind.Relative)
                :  new Uri($"Resources/Medias/deactivate.wav", UriKind.Relative);
            SoundPlayerUtils.Stream(SoundPlayer, uri);
            SoundPlayerUtils.Play(SoundPlayer);
        }


        /// <summary>
        /// 获取开关图片
        /// </summary>
        /// <param name="isOn">是否打开</param>
        /// <returns></returns>
        public static Uri GetSwitchUri(bool isOn) {
            if (isOn) {
                return new Uri($"pack://application:,,,/{AssemblyName};component/Resources/Images/icon_switch_green2.png");
            }
            return new Uri($"pack://application:,,,/{AssemblyName};component/Resources/Images/icon_switch_lightyellow.png");
        }
    }
}