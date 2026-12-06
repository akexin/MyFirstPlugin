using Newtonsoft.Json; // 引入 Newtonsoft.Json，用于序列化和反序列化 JSON 配置
using System.Globalization; // 引入 Globalization，使用固定的区域设置格式化字符串
using TShockAPI; // 引入 TShock API，用于访问保存路径与日志

namespace MyFirstPlugin; // 声明当前文件所属的命名空间

public class Config // 定义配置类
{ // 类定义开始
    public static readonly string PluginDirectory = Path.Combine(TShock.SavePath, Core.PluginName); // 插件配置目录路径（TShock 保存路径 + 插件名）
    public static readonly string ConfigPath = Path.Combine(PluginDirectory, "config.json"); // 配置文件的完整路径

    public static Config Settings { get; private set; } = new(); // 当前配置实例，外部只读，初始为默认配置

    /// <summary>Message sent to a player when they log in.</summary> // 说明文档注释：玩家登录时发送的消息
    public string WelcomeMessage { get; set; } = "Welcome to the server, {0}!"; // 欢迎消息，{0} 会被替换为玩家名称

    /// <summary>安全地把欢迎消息模板格式化为给玩家的文本（纯函数，便于测试）。</summary>
    public static string FormatWelcome(string? template, string playerName) // 格式化欢迎消息的方法
    { // 方法体开始
        if (string.IsNullOrWhiteSpace(template)) // 若模板为空或仅空白
        { // 条件块开始
            return $"Welcome to the server, {playerName}!"; // 返回内置的兜底欢迎语
        } // 条件块结束

        try // 尝试用模板格式化
        { // try 块开始
            return string.Format(CultureInfo.InvariantCulture, template, playerName); // 用固定区域设置格式化，避免受系统区域影响
        } // try 块结束
        catch (FormatException) // 捕获模板占位符非法（例如写成 {1}）导致的异常
        { // catch 块开始
            TShock.Log.ConsoleError($"[{Core.PluginName}] Invalid WelcomeMessage template: {template}"); // 输出模板非法的错误日志
            return $"Welcome to the server, {playerName}!"; // 返回内置的兜底欢迎语
        } // catch 块结束
    } // 方法体结束

    public static void Load() // 加载配置文件的方法
    { // 方法体开始
        if (!Directory.Exists(PluginDirectory)) // 如果插件配置目录不存在
        { // 条件块开始
            Directory.CreateDirectory(PluginDirectory); // 创建插件配置目录
        } // 条件块结束

        if (!File.Exists(ConfigPath)) // 如果配置文件不存在
        { // 条件块开始
            Save(); // 生成一份默认配置文件
            TShock.Log.ConsoleInfo($"[{Core.PluginName}] Created a new config at {ConfigPath}."); // 输出已创建新配置的日志
            return; // 结束方法
        } // 条件块结束

        try // 尝试读取并解析配置文件
        { // try 块开始
            var json = File.ReadAllText(ConfigPath); // 读取配置文件内容
            var settings = JsonConvert.DeserializeObject<Config>(json); // 将 JSON 反序列化为 Config 对象
            if (settings is null) // 如果反序列化结果为 null
            { // 条件块开始
                TShock.Log.ConsoleError($"[{Core.PluginName}] Config file was empty or invalid; keeping defaults."); // 输出配置为空的错误日志
                return; // 结束方法，保留默认配置
            } // 条件块结束

            Settings = settings; // 用解析出的配置替换当前配置（不再回写，避免丢弃用户自定义字段）
            TShock.Log.ConsoleInfo($"[{Core.PluginName}] Config loaded."); // 输出配置加载成功的日志
        } // try 块结束
        catch (Exception ex) // 捕获加载过程中的异常
        { // catch 块开始
            TShock.Log.ConsoleError($"[{Core.PluginName}] Failed to load config: {ex.Message}"); // 输出加载失败的错误日志
        } // catch 块结束
    } // 方法体结束

    public static void Save() // 保存配置文件的方法
    { // 方法体开始
        try // 尝试序列化并原子写入
        { // try 块开始
            var json = JsonConvert.SerializeObject(Settings, Formatting.Indented); // 将配置对象序列化为带缩进的 JSON 字符串
            var tempPath = ConfigPath + ".tmp"; // 临时文件路径
            File.WriteAllText(tempPath, json); // 先写入临时文件
            File.Move(tempPath, ConfigPath, overwrite: true); // 原子替换到正式文件，避免写一半崩溃损坏配置
        } // try 块结束
        catch (Exception ex) // 捕获写入过程中的异常
        { // catch 块开始
            TShock.Log.ConsoleError($"[{Core.PluginName}] Failed to save config: {ex.Message}"); // 输出保存失败的错误日志
        } // catch 块结束
    } // 方法体结束
} // 类定义结束
