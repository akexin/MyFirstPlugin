using TerrariaApi.Server; // 引入 Terraria 服务器 API，用于访问 TerrariaPlugin 类型

namespace MyFirstPlugin; // 声明当前文件所属的命名空间

public static class EventManager // 定义事件管理器静态类
{ // 类定义开始
    private static readonly List<PluginEvent> Events = new() // 插件事件组列表
    { // 集合初始化开始
        new PlayerEvents(), // 注册玩家相关事件组
    }; // 集合初始化结束

    public static void RegisterAll(TerrariaPlugin plugin) // 注册所有事件订阅的方法
    { // 方法体开始
        foreach (var pluginEvent in Events) // 遍历每一个事件组
        { // 循环体开始
            pluginEvent.Enable(plugin); // 启用事件组（订阅其中定义的事件）
        } // 循环体结束
    } // 方法体结束

    public static void DeregisterAll(TerrariaPlugin plugin) // 取消所有事件订阅的方法
    { // 方法体开始
        foreach (var pluginEvent in Events) // 遍历每一个事件组
        { // 循环体开始
            pluginEvent.Disable(plugin); // 禁用事件组（取消订阅其中定义的事件）
        } // 循环体结束
    } // 方法体结束
} // 类定义结束
