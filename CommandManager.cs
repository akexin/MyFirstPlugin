using TShockAPI; // 引入 TShock API，用于访问命令注册表与命令类型

namespace MyFirstPlugin; // 声明当前文件所属的命名空间

public static class CommandManager // 定义命令管理器静态类
{ // 类定义开始
    private static readonly List<PluginCommand> Commands = new() // 插件命令列表
    { // 集合初始化开始
        new HelloCommand(), // 注册示例 /hello 命令
    }; // 集合初始化结束

    public static void RegisterAll() // 注册所有插件命令的方法
    { // 方法体开始
        foreach (var command in Commands) // 遍历每一个插件命令
        { // 循环体开始
            Register(command); // 将命令注册到 TShock
        } // 循环体结束
    } // 方法体结束

    public static void DeregisterAll() // 移除所有插件命令的方法
    { // 方法体开始
        foreach (var command in Commands) // 遍历每一个插件命令
        { // 循环体开始
            if (command.Aliases.Length == 0) // 若命令没有别名则无法定位，跳过
            { // 条件块开始
                continue; // 跳过该命令
            } // 条件块结束

            var registered = TShockAPI.Commands.ChatCommands.Find(c => c.Name == command.Aliases[0]); // 查找已注册的同名命令
            if (registered is not null) // 如果找到了已注册的命令
            { // 条件块开始
                TShockAPI.Commands.ChatCommands.Remove(registered); // 从命令列表中移除它
            } // 条件块结束
        } // 循环体结束
    } // 方法体结束

    private static void Register(PluginCommand command) // 将单个插件命令注册到 TShock 的方法
    { // 方法体开始
        if (command.Aliases.Length == 0 || string.IsNullOrWhiteSpace(command.Aliases[0])) // 校验：别名必须存在且首别名非空
        { // 条件块开始
            TShock.Log.ConsoleError($"[{Core.PluginName}] Skipped a command with no valid alias."); // 输出跳过日志
            return; // 跳过该命令的注册
        } // 条件块结束

        var existing = TShockAPI.Commands.ChatCommands.Find(c => c.Name == command.Aliases[0]); // 查找是否已存在同名命令
        if (existing is not null) // 若已被注册（例如插件重载未清理干净）
        { // 条件块开始
            TShock.Log.ConsoleError($"[{Core.PluginName}] Command '{command.Aliases[0]}' is already registered; skipping."); // 输出冲突日志
            return; // 跳过重复注册，避免命令重复触发
        } // 条件块结束

        var tshockCommand = new Command(command.Permission, args => command.Execute(args), command.Aliases) // 创建 TShock 命令对象，绑定权限、执行逻辑与别名
        { // 对象初始化开始
            AllowServer = command.AllowServer, // 设置是否允许在服务器控制台执行
            HelpText = command.HelpText, // 设置命令帮助文本
        }; // 对象初始化结束

        TShockAPI.Commands.ChatCommands.Add(tshockCommand); // 将命令对象添加到 TShock 命令列表
    } // 方法体结束
} // 类定义结束
