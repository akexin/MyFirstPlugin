using TerrariaApi.Server; // 引入 Terraria 服务器 API，提供 TerrariaPlugin 等核心类型
using TShockAPI; // 引入 TShock API，用于访问日志等 TShock 功能

namespace MyFirstPlugin; // 声明当前文件所属的命名空间

[ApiVersion(2, 1)] // 声明插件所针对的 TShock API 版本（主版本 2，次版本 1）
public class Core : TerrariaPlugin // 定义插件入口类 Core，继承自 TerrariaPlugin
{ // 类定义开始
    public static readonly string PluginName = "MyFirstPlugin"; // 定义插件名称常量，供全局引用

    public override string Name => PluginName; // 重写插件名称属性，返回上面定义的常量
    public override string Author => "akexin"; // 重写作者属性，返回作者名称
    public override string Description => "A TShock plugin that greets players and adds a /hello command."; // 重写插件描述属性
    public override Version Version => typeof(Core).Assembly.GetName().Version ?? new Version(1, 0, 0); // 从程序集读取版本，避免与 csproj 的双来源漂移

    public Core(Terraria.Main game) : base(game) { } // 构造函数，将游戏实例传递给基类

    public override void Initialize() // 重写初始化方法，在插件加载时调用
    { // 方法体开始
        TShock.Log.ConsoleInfo($"[{PluginName}] Initializing..."); // 向控制台输出初始化日志

        Config.Load(); // 加载插件配置文件
        CommandManager.RegisterAll(); // 注册所有插件命令
        EventManager.RegisterAll(this); // 注册所有事件订阅
    } // 方法体结束

    protected override void Dispose(bool disposing) // 重写释放方法，在插件卸载时调用
    { // 方法体开始
        if (disposing) // 仅在托管资源需要释放时执行
        { // 条件块开始
            EventManager.DeregisterAll(this); // 取消订阅所有事件
            CommandManager.DeregisterAll(); // 移除所有已注册的命令
        } // 条件块结束

        base.Dispose(disposing); // 调用基类的释放逻辑
    } // 方法体结束
} // 类定义结束
