using TerrariaApi.Server; // 引入 Terraria 服务器 API，用于访问 TerrariaPlugin 类型

namespace MyFirstPlugin; // 声明当前文件所属的命名空间

/// <summary>Base type for a group of TShock/TerrariaServer event subscriptions.</summary> // 说明文档注释：TShock/TerrariaServer 事件订阅组的基类型
public abstract class PluginEvent // 定义抽象事件基类
{ // 类定义开始
    public abstract void Enable(TerrariaPlugin plugin); // 抽象启用方法，由具体事件组实现（订阅事件）
    public abstract void Disable(TerrariaPlugin plugin); // 抽象禁用方法，由具体事件组实现（取消订阅事件）
} // 类定义结束
