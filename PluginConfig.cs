using System;

namespace WpsPluginManager
{
    public static class PluginConfig
    {
        public static string PluginName { get; set; } = "论文格式助手";
        public static string PluginUrl { get; set; } = "https://www.geshi.net/plugin/";
        public static bool IsDebug { get; set; } = false;
        public static string ConfigName { get; set; } = "论文格式助手辅助安装工具";
        public static string OutputName { get; set; } = "WpsPluginManager.exe";
    }
}
