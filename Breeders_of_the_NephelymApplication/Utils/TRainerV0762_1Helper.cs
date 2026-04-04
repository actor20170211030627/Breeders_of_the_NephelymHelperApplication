using System;
using System.Reflection;

namespace Breeders_of_the_NephelymHelperApplication.Utils {
    public static class TRainerV0762_1Helper {
        // public const string ProcessName = "Breeders_of_the_Nephelym";
        //上面那个获取不到值
        public const string ProcessName = "OBF-Win64-Shipping";
        private const string ModuleName = "OBF-Win64-Shipping.exe";
        
        //闪亮(Shiny)💰
        public const string Shiny = ModuleName + "+0x04177838,0x228,0x270";
        //星星⭐️
        public const string Star  = ModuleName + "+0x04177838,0x228,0x274";
        //人物等级
        public const string Level = ModuleName + "+0x04177838,0x228,0x720,0x3708";
        
        //欲望透明度(橙条[0, 1]) 好像不会变了? 没找到!!!
        // private const string Lust_Progress_Transparency = ModuleName + "+0x041D6920,0x190,0x0,0x40,0x44";
        //欲望实际值(橙条, ↑ + 8)
        private const string Lust_Value = ModuleName + "+0x04177838,0x228,0x720,0x3710";
        //欲望最大值(橙条, ↑ + 4) 没找到!!!
        // private const string Lust_Max = ModuleName + "+0x03F79500,0x268,0x220,0xBE4";
        //欲望进度(橙条[0, 1]) 0.5也填满, 瞎显示, 有问题???
        private const string Lust_Progress = ModuleName + "+0x04177820,0x428,0x408,0x270";
        
        // Libido 性欲(↑ + 4)
        public const string Libido = ModuleName + "+0x04177838,0x228,0x720,0x3714";
        // Fertility 生育力(↑ + 4)
        public const string Fertility = ModuleName + "+0x04177838,0x228,0x720,0x371C";
        // Aptitude 资质(↑ + 4)
        public const string Aptitude = ModuleName + "+0x04177838,0x228,0x720,0x3724";
        
        //Spirit Progress 精神力进度(蓝条[0, 1]) 有问题, 瞎显示, 没找到!!!
        // public const string Spirit_Progress = ModuleName + "+0x03F79B70,0x3B0,0x3E0,0x640";
        //Spirit Value 精神力实际值(蓝条)
        public const string Spirit_Value    = ModuleName + "+0x041777D8,0x328";
        //Spirit Max 精神力最大值?(蓝条, ↑ + 4)
        public const string Spirit_Max    = ModuleName + "+0x041777D8,0x32C";


        private const string YAxis  = ModuleName + "+0x04177848,0x270,0x40,0xC0,0x1D0";
        private const string XAxis  = ModuleName + "+0x04177848,0x270,0x40,0xC0,0x1D4";
        private const string ZAxis  = ModuleName + "+0x04177848,0x270,0x40,0xC0,0x1D8";

        
        public static readonly string StrAbout = TRainerV0738_AlphaHelper.StrAbout;

        // 原来的变量 → 改成属性，赋值时自动触发同步
        private static bool _isPlayAng = true;
        //是否播放Ang
        public static bool IsPlayAng{
            get => _isPlayAng;
            set {
                _isPlayAng = value;
                TRainerV0738_AlphaHelper.IsPlayAng = value;
            }
        }


        public static void ShinyAdd(int value) {
            TRainerV0738_AlphaHelper.ShinyAdd(value, Shiny);
        }

        public static void StarAdd(int value) {
            TRainerV0738_AlphaHelper.StarAdd(value, Star);
        }

        public static void LevelAdd(int value) {
            TRainerV0738_AlphaHelper.LevelAdd(value, Level);
        }

        // public static void StrengthAdd(int value) {
        //     TRainerV0738_AlphaHelper.StrengthAdd(value, Strength);
        // }

        /// <summary>
        /// 性欲+
        /// </summary>
        /// <param name="value"></param>
        public static void LibidoAdd(int value) {
            int currentValue = MemoryDllUtils.ReadInt(Libido);
            bool isSuccess = MemoryDllUtils.WriteInt(Libido, currentValue + value);
            if (isSuccess) {
                PlayAng();
            } else {
                Console.WriteLine($"性欲+{value}失败!");
            }
        }

        public static void FertilityAdd(int value) {
            TRainerV0738_AlphaHelper.FertilityAdd(value, Fertility);
        }

        /// <summary>
        /// 资质+
        /// </summary>
        /// <param name="value"></param>
        public static void AptitudeAdd(int value) {
            int currentValue = MemoryDllUtils.ReadInt(Aptitude);
            bool isSuccess = MemoryDllUtils.WriteInt(Aptitude, currentValue + value);
            if (isSuccess) {
                PlayAng();
            } else {
                Console.WriteLine($"资质+{value}失败!");
            }
        }

        // public static void AllureAdd(int value) {
        //     TRainerV0738_AlphaHelper.AllureAdd(value, Allure);
        // }

        // public static void WillpowerAdd(int value) {
        //     TRainerV0738_AlphaHelper.WillpowerAdd(value, Willpower);
        // }

        // public static void DexterityAdd(int value) {
        //     TRainerV0738_AlphaHelper.DexterityAdd(value, Dexterity);
        // }


        public static void ZAxisEdit(bool isUp, int value) {
            TRainerV0738_AlphaHelper.ZAxisEdit(isUp, value, ZAxis);
        }

        /// <summary>
        /// 是否冻结闪亮(Shiny)💰
        /// </summary>
        /// <param name="isFreeze"></param>
        public static void FreezeShiny(bool isFreeze) {
            TRainerV0738_AlphaHelper.FreezeShiny(isFreeze, Shiny);
        }

        /// <summary>
        /// 是否冻结五角星⭐️
        /// </summary>
        /// <param name="isFreeze"></param>
        public static void FreezeStar(bool isFreeze) {
            TRainerV0738_AlphaHelper.FreezeStar(isFreeze, Star);
        }

        /// <summary>
        /// 获取欲望进度[0, 1]
        /// </summary>
        /// <returns></returns>
        // public static float GetLustProgress() {
        //     return TRainerV0738_AlphaHelper.GetLustProgress(Lust_Progress);
        // }

        /// <summary>
        /// 设置欲望
        /// </summary>
        /// <param name="lustProgress">欲望进度[0, 1]</param>
        /// <param name="isFreeze"></param>
        /// <param name="isPlayAng"></param>
        public static void SetLustProgress(float lustProgress, bool isFreeze, bool isPlayAng) {
            // TRainerV0738_AlphaHelper.SetLustProgress(lustProgress, isFreeze, isPlayAng,
            //     Lust_Value, Lust_Max, Lust_Progress, Lust_Progress_Transparency);
            if (lustProgress > 1) {
                lustProgress = 1;
            } else if (lustProgress < 0) {
                lustProgress = 0;
            }
            // int lustMax = MemoryDllUtils.ReadInt(Lust_Max);
            // int lustValue = (int)(lustProgress * lustMax);
            int lustValue = MemoryDllUtils.ReadInt(Lust_Value);
            if (isFreeze) {
                // bool isSuccess0 = MemoryDllUtils.FreezeValue(Lust_Progress, "float", lustProgress);
                // bool isSuccess1 = MemoryDllUtils.FreezeValue(Lust_Progress_Transparency, "float", lustProgress);
                bool isSuccess0 = true;
                bool isSuccess1 = true;
                bool isSuccess2 = MemoryDllUtils.FreezeValue(Lust_Value, "int", lustValue);
                if (isSuccess0 && isSuccess1 && isSuccess2) {
                    if (isPlayAng) PlayAng();
                } else {
                    Console.WriteLine("冻结欲望 失败!");
                }
            } else {
                // MemoryDllUtils.UnfreezeValue(Lust_Progress);
                // MemoryDllUtils.UnfreezeValue(Lust_Progress_Transparency);
                MemoryDllUtils.UnfreezeValue(Lust_Value);
                // bool isSuccess0 = MemoryDllUtils.WriteFloat(Lust_Progress, lustProgress);
                // bool isSuccess1 = MemoryDllUtils.WriteFloat(Lust_Progress_Transparency, lustProgress);
                // bool isSuccess2 = MemoryDllUtils.WriteInt(Lust_Value, lustValue);
                bool isSuccess0 = true;
                bool isSuccess1 = true;
                bool isSuccess2 = true;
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
        public static float GetSpiritProgress() {
            // return TRainerV0738_AlphaHelper.GetSpiritProgress(Spirit_Progress);
            int spiritValue = MemoryDllUtils.ReadInt(Spirit_Value);
            int spiritMax = MemoryDllUtils.ReadInt(Spirit_Max);
            if (spiritMax <= 0) return 0;
            return spiritValue * 1.0f / spiritMax;
        }

        /// <summary>
        /// 设置精神力
        /// </summary>
        /// <param name="spiritProgress">Spirit进度[0, 1]</param>
        /// <param name="isFreeze"></param>
        /// <param name="isPlayAng"></param>
        public static void SetSpiritProgress(float spiritProgress, bool isFreeze, bool isPlayAng) {
            // TRainerV0738_AlphaHelper.SetSpiritProgress(spiritProgress, isFreeze, isPlayAng,
            //     Spirit_Value, Spirit_Max, Spirit_Progress);
            if (spiritProgress > 1) {
                spiritProgress = 1;
            } else if (spiritProgress < 0) {
                spiritProgress = 0;
            }
            int spiritMax = MemoryDllUtils.ReadInt(Spirit_Max);
            int spiritValue = (int)(spiritProgress * spiritMax);
            if (isFreeze) {
                // bool isSuccess0 = MemoryDllUtils.FreezeValue(Spirit_Progress, "float", spiritProgress);
                bool isSuccess1 = MemoryDllUtils.FreezeValue(Spirit_Value, "int", spiritValue);
                bool isSuccess0 = true;
                if (isSuccess0 && isSuccess1) {
                    if (isPlayAng) PlayAng();
                } else {
                    Console.WriteLine("冻结精神力 失败!");
                }
            } else {
                // MemoryDllUtils.UnfreezeValue(Spirit_Progress);
                MemoryDllUtils.UnfreezeValue(Spirit_Value);
                // bool isSuccess0 = MemoryDllUtils.WriteFloat(Spirit_Progress, spiritProgress);
                bool isSuccess0 = true;
                bool isSuccess1 = MemoryDllUtils.WriteInt(Spirit_Value, spiritValue);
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
        public static void Teleport(float[] coordinate, string failureStr) {
            TRainerV0738_AlphaHelper.Teleport(coordinate, failureStr, XAxis, YAxis, ZAxis);
        }


        //播放ang
        public static void PlayAng() {
            TRainerV0738_AlphaHelper.PlayAng();
        }

        //播放click
        public static void PlayClick() {
            TRainerV0738_AlphaHelper.PlayClick();
        }

        //播放activate
        public static void PlayActivate(bool isTRainerOpen) {
            TRainerV0738_AlphaHelper.PlayActivate(isTRainerOpen);
        }


        /// <summary>
        /// 获取开关图片
        /// </summary>
        /// <param name="isOn">是否打开</param>
        /// <returns></returns>
        public static Uri GetSwitchUri(bool isOn) {
            return TRainerV0738_AlphaHelper.GetSwitchUri(isOn);
        }
    }
}