using TShockAPI; // 引入 TShock API，用于访问 CommandArgs 类型

namespace MyFirstPlugin; // 声明当前文件所属的命名空间

public class HelloCommand : PluginCommand // 定义示例命令类，继承自 PluginCommand
{ // 类定义开始
    public override string[] Aliases { get; } = new[] { "hello" }; // 定义命令别名：/hello
    public override string Permission { get; } = "myfirstplugin.hello"; // 定义所需权限节点
    public override string HelpText { get; } = "Says hello back to you. Usage: /hello [name]"; // 定义命令帮助文本

    public override void Execute(CommandArgs args) // 重写执行方法，处理命令逻辑
    { // 方法体开始
        if (args.Player is null) // 若在服务器控制台执行（没有玩家对象）
        { // 条件块开始
            TShock.Log.ConsoleInfo($"[{Core.PluginName}] /hello executed from console."); // 控制台分支：只记录日志
            return; // 结束方法
        } // 条件块结束

        var player = args.Player; // 获取执行命令的玩家
        if (args.Parameters.Count > 0) // 若带有参数，例如 /hello 世界
        { // 条件块开始
            player.SendSuccessMessage($"Hello, {args.Parameters[0]}! (from {player.Name})"); // 向发言者名字致敬并标注来源
            return; // 结束方法
        } // 条件块结束

        player.SendSuccessMessage($"Hello, {player.Name}!"); // 无参数时，向该玩家发送问候消息
    } // 方法体结束
} // 类定义结束
