using TShockAPI; // 引入 TShock API，用于访问 CommandArgs 类型

namespace MyFirstPlugin; // 声明当前文件所属的命名空间

public class HelloCommand : PluginCommand // 定义示例命令类，继承自 PluginCommand
{ // 类定义开始
    public override string[] Aliases { get; } = new[] { "hello" }; // 定义命令别名：/hello
    public override string Permission { get; } = "myfirstplugin.hello"; // 定义所需权限节点
    public override string HelpText { get; } = "Says hello back to you."; // 定义命令帮助文本

    public override void Execute(CommandArgs args) // 重写执行方法，处理命令逻辑
    { // 方法体开始
        var player = args.Player; // 获取执行命令的玩家
        player.SendSuccessMessage($"Hello, {player.Name}!"); // 向该玩家发送问候消息
    } // 方法体结束
} // 类定义结束
