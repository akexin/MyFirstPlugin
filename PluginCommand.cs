using TShockAPI; // 引入 TShock API，用于访问 CommandArgs 类型

namespace MyFirstPlugin; // 声明当前文件所属的命名空间

/// <summary>Base type for a plugin command.</summary> // 说明文档注释：插件命令的基类型
public abstract class PluginCommand // 定义抽象命令基类
{ // 类定义开始
    public virtual bool AllowServer => true; // 是否允许在服务器控制台执行，默认为 true
    public virtual string[] Aliases { get; } = Array.Empty<string>(); // 命令的别名数组，默认为空
    public virtual string Permission { get; } = string.Empty; // 执行命令所需权限，默认为空表示无限制
    public virtual string HelpText { get; } = string.Empty; // 命令的帮助文本，默认为空

    public abstract void Execute(CommandArgs args); // 抽象执行方法，由具体命令实现
} // 类定义结束
