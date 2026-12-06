# C# 插件开发教程（总纲）

本教程系统介绍如何使用 **C#** 开发 **TShock 6.2.1**（Terraria 1.4.5.x）插件，基于 **.NET 9**。
内容以本项目 `MyFirstPlugin` 为范例，涵盖从零开始到进阶开发的完整流程。

> 📘 **配套学习**：每一步都提供了 **[菜鸟教程（runoob.com）](https://www.runoob.com/csharp/csharp-tutorial.html)** 的对应章节链接。
> 遇到不懂的 C# 语法，点开链接即可查看通俗易懂的基础讲解，边学边做效果最佳。

---

## 目录

1. [环境与基础知识](#一环境与基础知识)
2. [项目结构总览](#二项目结构总览)
3. [插件入口：TerrariaPlugin](#三插件入口terrariaplugin)
4. [命令系统：PluginCommand](#四命令系统plugincommand)
5. [事件系统：PluginEvent](#五事件系统pluginevent)
6. [配置文件：Config](#六配置文件config)
7. [实战：添加一个完整功能](#七实战添加一个完整功能)
8. [C# 语法要点速查](#八c-语法要点速查)
9. [调试与日志](#九调试与日志)
10. [常见错误与排查](#十常见错误与排查)
11. [学习路径建议](#十一学习路径建议)
12. [菜鸟教程 C# 学习路线（附录）](#十二菜鸟教程-c-学习路线附录)

---

## 学习步骤总览（配合菜鸟教程）

下表把「本项目开发步骤」与「菜鸟教程对应章节」一一对应，建议按顺序推进：

| 步骤 | 你要做的事 | 菜鸟教程对应章节 |
| --- | --- | --- |
| 1️⃣ 环境搭建 | 安装 .NET 9 SDK、VS Code | [C# 环境设置](https://www.runoob.com/csharp/csharp-environment-setup.html) |
| 2️⃣ 认识 C# 程序 | 理解程序结构、命名空间 | [C# 程序结构](https://www.runoob.com/csharp/csharp-program-structure.html)、[C# 基本语法](https://www.runoob.com/csharp/csharp-basic-syntax.html) |
| 3️⃣ 变量与数据类型 | 理解 string/int 等 | [C# 数据类型](https://www.runoob.com/csharp/csharp-data-types.html)、[C# 变量](https://www.runoob.com/csharp/csharp-variables.html) |
| 4️⃣ 面向对象 | 类、继承、封装、多态 | [C# 类](https://www.runoob.com/csharp/csharp-class.html)、[C# 继承](https://www.runoob.com/csharp/csharp-inheritance.html)、[C# 多态性](https://www.runoob.com/csharp/csharp-polymorphism.html) |
| 5️⃣ 属性与方法 | get/set、方法定义 | [C# 属性(Property)](https://www.runoob.com/csharp/csharp-property.html)、[C# 方法](https://www.runoob.com/csharp/csharp-methods.html) |
| 6️⃣ 委托与事件 | 订阅服务器事件 | [C# 委托](https://www.runoob.com/csharp/csharp-delegate.html)、[C# 事件](https://www.runoob.com/csharp/csharp-event.html) |
| 7️⃣ 集合与泛型 | List、命令参数 | [C# 集合](https://www.runoob.com/csharp/csharp-collection.html)、[C# 泛型](https://www.runoob.com/csharp/csharp-generic.html) |
| 8️⃣ 异常与文件 | try/catch、读写配置 | [C# 异常处理](https://www.runoob.com/csharp/csharp-exception-handling.html)、[C# 文件的输入与输出](https://www.runoob.com/csharp/csharp-file-io.html) |

---

## 一、环境与基础知识

### 1.1 必备环境

| 项目 | 版本 | 说明 |
| --- | --- | --- |
| .NET SDK | 9.0 | 编译插件的工具链 |
| TShock | 6.2.1 | 插件运行的目标服务端 |
| TSAPI | 6.2.1 | Terraria 服务器 API 包 |
| 编辑器 | VS Code | 见 [构建教程.md](构建教程.md) |

### 1.2 什么是插件（Plugin）

TShock 插件本质是一个 **.dll 动态链接库**，被加载进 TShock 服务端进程后，
可以：

- 注册新的聊天命令（如 `/hello`）；
- 订阅服务器事件（如玩家登录、方块破坏）；
- 读写自己的配置文件；
- 调用 TShock/Terraria 的全部 API。

插件的生命周期由基类 `TerrariaPlugin` 管理，你只需实现几个关键方法。

### 1.3 C# 语言基础要求

开发插件前，建议掌握：

- 类（class）、继承（`: Base`）、抽象类（`abstract`）、重写（`override`、`virtual`）；
- 命名空间（`namespace`）、`using` 指令；
- 属性（`{ get; set; }`）与表达式主体成员（`=>`）；
- 委托与事件（`event`、`+=`、`-=`）；
- 泛型集合（`List<T>`）、LINQ（`Find`、`Where` 等）；
- 字符串插值（`$"..."`）与 `null` 安全（`is null`、`?.`）。

> 若这些概念还不熟悉，可先跳到 [第八节 C# 语法要点速查](#八c-语法要点速查) 快速过一遍。

### 1.4 配套菜鸟教程（零基础入门）

如果你完全没接触过 C#，建议先花 1~2 天过一遍菜鸟教程的入门部分：

| 学习内容 | 菜鸟教程链接 |
| --- | --- |
| C# 教程首页 | <https://www.runoob.com/csharp/csharp-tutorial.html> |
| C# 环境设置 | <https://www.runoob.com/csharp/csharp-environment-setup.html> |
| C# 程序结构 | <https://www.runoob.com/csharp/csharp-program-structure.html> |
| C# 基本语法 | <https://www.runoob.com/csharp/csharp-basic-syntax.html> |
| C# 数据类型 | <https://www.runoob.com/csharp/csharp-data-types.html> |
| C# 变量 | <https://www.runoob.com/csharp/csharp-variables.html> |
| C# 常量 | <https://www.runoob.com/csharp/csharp-constants.html> |
| C# 运算符 | <https://www.runoob.com/csharp/csharp-operators.html> |
| C# 判断与循环 | <https://www.runoob.com/csharp/csharp-if-else.html>、<https://www.runoob.com/csharp/csharp-loops.html> |
| C# 字符串 | <https://www.runoob.com/csharp/csharp-string.html> |

> 💡 菜鸟教程还有 **在线 C# 编译器**，可以直接练习：<https://www.runoob.com/try/runcode.php?filename=HelloWorld&type=cs>

---

## 二、项目结构总览

本项目采用「**入口 + 管理器 + 基类 + 具体实现**」的分层设计：

```
MyFirstPlugin/
├── Core.cs                  # 插件入口（TerrariaPlugin），负责组装
├── Config.cs                # 配置读写
├── CommandManager.cs        # 命令注册/移除（管理器）
├── EventManager.cs          # 事件注册/移除（管理器）
├── PluginCommand.cs         # 命令基类 PluginCommand
├── Models/
│   └── PluginEvent.cs       # 事件基类 PluginEvent
├── Commands/
│   └── HelloCommand.cs      # 具体命令实现
└── Events/
    └── PlayerEvents.cs      # 具体事件实现
```

### 设计思路

```mermaid
graph TD
    A[Core 入口] -->|Initialize| B[Config.Load]
    A -->|Initialize| C[CommandManager.RegisterAll]
    A -->|Initialize| D[EventManager.RegisterAll]
    C --> E[HelloCommand]
    D --> F[PlayerEvents]
    A -->|Dispose| G[EventManager.DeregisterAll]
    A -->|Dispose| H[CommandManager.DeregisterAll]
```

- **Core** 只负责"组装"，不写业务逻辑；
- **Manager** 负责批量注册/移除，新增功能时只需往列表里加一项；
- **基类**（`PluginCommand` / `PluginEvent`）定义统一接口；
- **具体实现**放在 `Commands/`、`Events/` 目录中，保持整洁。

> 这种设计的好处：新增命令或事件时，**几乎不用改动 Core 和 Manager**，扩展性极强。

---

## 三、插件入口：TerrariaPlugin

`Core.cs` 是插件的心脏。每个插件都必须有一个继承自 `TerrariaPlugin` 的类。

### 3.1 完整代码

```csharp
using TerrariaApi.Server; // 引入 Terraria 服务器 API
using TShockAPI;          // 引入 TShock API

namespace MyFirstPlugin;  // 命名空间

[ApiVersion(2, 1)]        // 声明针对的 API 版本（必须）
public class Core : TerrariaPlugin
{
    // 插件名称常量，供全局引用
    public static readonly string PluginName = "MyFirstPlugin";

    // ==== 以下是元数据属性，必须重写 ====
    public override string Name => PluginName;              // 插件名
    public override string Author => "Your name";           // 作者
    public override string Description => "...";            // 描述
    public override Version Version => new Version(1, 0, 0); // 版本

    // 构造函数：把游戏实例传给基类（固定写法）
    public Core(Terraria.Main game) : base(game) { }

    // 插件加载时调用：在这里做初始化
    public override void Initialize()
    {
        TShock.Log.ConsoleInfo($"[{PluginName}] Initializing...");

        Config.Load();                    // 1. 加载配置
        CommandManager.RegisterAll();     // 2. 注册命令
        EventManager.RegisterAll(this);   // 3. 注册事件
    }

    // 插件卸载时调用：在这里做清理
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            EventManager.DeregisterAll(this); // 取消事件订阅
            CommandManager.DeregisterAll();   // 移除命令
        }
        base.Dispose(disposing);              // 调用基类清理
    }
}
```

### 3.2 关键点解析

| 成员 | 作用 | 是否必须 |
| --- | --- | --- |
| `[ApiVersion(2, 1)]` | 告诉 TShock 该插件兼容 2.1 版 API | ✅ 必须 |
| `Name` / `Author` / `Description` / `Version` | 插件元数据 | ✅ 必须重写 |
| 构造函数 `Core(Main game)` | 传递游戏实例，固定写法 | ✅ 必须 |
| `Initialize()` | 加载时的初始化入口 | ✅ 必须 |
| `Dispose(bool)` | 卸载时的清理入口 | ✅ 强烈建议 |

> ⚠️ **重要原则**：`Initialize` 里注册了什么，`Dispose` 里就要移除什么。
> 否则插件重载时会出现重复注册（命令重复、事件触发多次）的问题。

### 3.3 本节涉及的 C# 知识点（菜鸟教程）

本节代码用到了类、继承、方法重写、属性、特性等概念，对应菜鸟教程：

| 代码中的写法 | 含义 | 菜鸟教程链接 |
| --- | --- | --- |
| `public class Core : TerrariaPlugin` | 类与继承 | [C# 类](https://www.runoob.com/csharp/csharp-class.html)、[C# 继承](https://www.runoob.com/csharp/csharp-inheritance.html) |
| `public override string Name => ...` | 方法/属性的重写 | [C# 多态性](https://www.runoob.com/csharp/csharp-polymorphism.html) |
| `public string Name { get; }` | 属性 | [C# 属性](https://www.runoob.com/csharp/csharp-property.html) |
| `[ApiVersion(2, 1)]` | 特性（Attribute） | [C# 特性](https://www.runoob.com/csharp/csharp-attribute.html) |
| `public Core(Terraria.Main game) : base(game)` | 构造函数与 base | [C# 类](https://www.runoob.com/csharp/csharp-class.html) |
| `public override void Initialize()` | 方法定义 | [C# 方法](https://www.runoob.com/csharp/csharp-methods.html) |

---

## 四、命令系统：PluginCommand

TShock 命令的写法在本项目中被封装成基类，让新命令的开发更简单。

### 4.1 基类定义（`PluginCommand.cs`）

```csharp
using TShockAPI;

namespace MyFirstPlugin;

// 命令基类：所有命令都继承它
public abstract class PluginCommand
{
    public virtual bool AllowServer => true;                          // 是否允许控制台执行
    public virtual string[] Aliases { get; } = Array.Empty<string>(); // 别名（不含斜杠）
    public virtual string Permission { get; } = string.Empty;         // 权限节点（空=人人可用）
    public virtual string HelpText { get; } = string.Empty;           // 帮助文本

    // 抽象方法：具体命令必须实现
    public abstract void Execute(CommandArgs args);
}
```

### 4.2 具体命令（`Commands/HelloCommand.cs`）

```csharp
using TShockAPI;

namespace MyFirstPlugin;

public class HelloCommand : PluginCommand
{
    public override string[] Aliases { get; } = new[] { "hello" };      // /hello
    public override string Permission { get; } = "myfirstplugin.hello"; // 权限节点
    public override string HelpText { get; } = "Says hello back to you.";

    public override void Execute(CommandArgs args)
    {
        var player = args.Player;
        player.SendSuccessMessage($"Hello, {player.Name}!");
    }
}
```

### 4.3 常用命令 API

| 成员 | 说明 |
| --- | --- |
| `args.Player` | 执行命令的玩家对象 |
| `args.Parameters` | 命令参数列表（`List<string>`），如 `/tp Steve` 得到 `["Steve"]` |
| `args.Message` | 玩家输入的完整原始消息 |
| `player.SendSuccessMessage(msg)` | 发送绿色成功消息 |
| `player.SendInfoMessage(msg)` | 发送蓝色信息消息 |
| `player.SendErrorMessage(msg)` | 发送红色错误消息 |

### 4.4 带参数的命令示例

```csharp
public override void Execute(CommandArgs args)
{
    // 没带参数时的处理
    if (args.Parameters.Count == 0)
    {
        args.Player.SendErrorMessage("用法: /greet <玩家名>");
        return;
    }

    // 取出第一个参数
    string targetName = args.Parameters[0];
    args.Player.SendInfoMessage($"你向 {targetName} 打了招呼！");
}
```

### 4.5 本节涉及的 C# 知识点（菜鸟教程）

| 代码中的写法 | 含义 | 菜鸟教程链接 |
| --- | --- | --- |
| `public abstract class PluginCommand` | 抽象类 | [C# 抽象类](https://www.runoob.com/csharp/csharp-abstraction.html) |
| `public abstract void Execute(...)` | 抽象方法 | [C# 方法](https://www.runoob.com/csharp/csharp-methods.html) |
| `public virtual string[] Aliases` | 虚成员（可重写） | [C# 多态性](https://www.runoob.com/csharp/csharp-polymorphism.html) |
| `new[] { "hello" }` | 数组 | [C# 数组](https://www.runoob.com/csharp/csharp-array.html) |
| `args.Parameters.Count == 0` | if 判断 | [C# 判断](https://www.runoob.com/csharp/csharp-if-else.html) |
| `$"Hello, {player.Name}!"` | 字符串插值 | [C# 字符串](https://www.runoob.com/csharp/csharp-string.html) |

---

## 五、事件系统：PluginEvent

事件用于"监听"服务器中发生的事情（玩家登录、重载配置等）。

### 5.1 基类定义（`Models/PluginEvent.cs`）

```csharp
using TerrariaApi.Server;

namespace MyFirstPlugin;

// 事件组基类：一组相关的事件订阅
public abstract class PluginEvent
{
    public abstract void Enable(TerrariaPlugin plugin);   // 订阅事件
    public abstract void Disable(TerrariaPlugin plugin);  // 取消订阅
}
```

### 5.2 具体事件（`Events/PlayerEvents.cs`）

```csharp
using TerrariaApi.Server;
using TShockAPI.Hooks;

namespace MyFirstPlugin;

public class PlayerEvents : PluginEvent
{
    // 启用：订阅事件（用 += ）
    public override void Enable(TerrariaPlugin plugin)
    {
        TShockAPI.Hooks.PlayerHooks.PlayerPostLogin += OnPlayerPostLogin;
        GeneralHooks.ReloadEvent += OnReload;
    }

    // 禁用：取消订阅（用 -= ，必须与 Enable 一一对应）
    public override void Disable(TerrariaPlugin plugin)
    {
        TShockAPI.Hooks.PlayerHooks.PlayerPostLogin -= OnPlayerPostLogin;
        GeneralHooks.ReloadEvent -= OnReload;
    }

    // 事件处理方法
    private void OnPlayerPostLogin(PlayerPostLoginEventArgs e)
    {
        e.Player.SendInfoMessage(
            string.Format(Config.Settings.WelcomeMessage, e.Player.Name));
    }

    private void OnReload(ReloadEventArgs e)
    {
        Config.Load();
        e.Player.SendSuccessMessage($"[{Core.PluginName}] Config reloaded.");
    }
}
```

### 5.3 常用 TShock 事件速查

| 事件 | 触发时机 | 事件参数类型 |
| --- | --- | --- |
| `PlayerHooks.PlayerPostLogin` | 玩家成功登录后 | `PlayerPostLoginEventArgs` |
| `PlayerHooks.PlayerLogout` | 玩家登出 | `PlayerLogoutEventArgs` |
| `GeneralHooks.ReloadEvent` | 执行 `/reload` | `ReloadEventArgs` |
| `ServerApi.Hooks.ServerChat` | 玩家发送聊天消息 | `ServerChatEventArgs` |
| `ServerApi.Hooks.NpcKilled` | NPC 被击杀 | `NpcKilledEventArgs` |
| `GetDataHandlers` | 网络数据包（如破坏方块） | 各种 `*EventArgs` |

> 事件命名约定：处理方法一般命名为 `OnXxx`，用 `+=` 订阅，用 `-=` 取消。

### 5.4 本节涉及的 C# 知识点（菜鸟教程）

事件订阅是本项目最核心的 C# 概念之一，强烈建议重点学习：

| 代码中的写法 | 含义 | 菜鸟教程链接 |
| --- | --- | --- |
| `SomeEvent += Handler` | 事件订阅（委托） | [C# 事件](https://www.runoob.com/csharp/csharp-event.html) |
| `SomeEvent -= Handler` | 取消订阅 | [C# 委托](https://www.runoob.com/csharp/csharp-delegate.html) |
| `private void OnPlayerPostLogin(...)` | 私有方法 | [C# 方法](https://www.runoob.com/csharp/csharp-methods.html) |
| `string.Format(..., e.Player.Name)` | 字符串格式化 | [C# 字符串](https://www.runoob.com/csharp/csharp-string.html) |

---

## 六、配置文件：Config

### 6.1 代码（`Config.cs`）

```csharp
using Newtonsoft.Json; // JSON 序列化
using TShockAPI;

namespace MyFirstPlugin;

public class Config
{
    // 配置目录与文件路径
    public static readonly string PluginDirectory = Path.Combine(TShock.SavePath, Core.PluginName);
    public static readonly string ConfigPath = Path.Combine(PluginDirectory, "config.json");

    // 全局配置实例
    public static Config Settings { get; private set; } = new();

    // ==== 配置项写在这里 ====
    public string WelcomeMessage { get; set; } = "Welcome to the server, {0}!";

    // 加载配置
    public static void Load()
    {
        if (!Directory.Exists(PluginDirectory))
            Directory.CreateDirectory(PluginDirectory);

        if (!File.Exists(ConfigPath))
        {
            Save(); // 不存在就生成默认配置
            return;
        }

        try
        {
            var json = File.ReadAllText(ConfigPath);
            var settings = JsonConvert.DeserializeObject<Config>(json);
            if (settings is null) return;
            Settings = settings;
            Save(); // 回写，规范化格式
        }
        catch (Exception ex)
        {
            TShock.Log.ConsoleError($"[{Core.PluginName}] Failed to load config: {ex.Message}");
        }
    }

    // 保存配置
    public static void Save()
    {
        var json = JsonConvert.SerializeObject(Settings, Formatting.Indented);
        File.WriteAllText(ConfigPath, json);
    }
}
```

### 6.2 添加新配置项只需两步

1. 在 `Config` 类里加一个属性：

```csharp
public int MaxHomes { get; set; } = 5;
```

2. 代码里通过 `Config.Settings.MaxHomes` 访问即可。

生成的 `config.json` 会自动包含新字段，无需手动改文件。

### 6.3 配置路径

配置保存在：

```
tshock/MyFirstPlugin/config.json
```

游戏内使用 `/reload`（需 `tshock.cfg.reload` 权限）即可重新加载。

### 6.4 本节涉及的 C# 知识点（菜鸟教程）

| 代码中的写法 | 含义 | 菜鸟教程链接 |
| --- | --- | --- |
| `Path.Combine(...)` | 路径拼接（.NET 类库） | [C# 文件的输入与输出](https://www.runoob.com/csharp/csharp-file-io.html) |
| `File.Exists` / `File.ReadAllText` / `File.WriteAllText` | 文件读写 | [C# 文件的输入与输出](https://www.runoob.com/csharp/csharp-file-io.html) |
| `try { } catch (Exception ex) { }` | 异常处理 | [C# 异常处理](https://www.runoob.com/csharp/csharp-exception-handling.html) |
| `if (settings is null)` | 类型判断与 null 检查 | [C# 可空类型](https://www.runoob.com/csharp/csharp-nullable.html) |
| JSON 序列化 | 对象转字符串 | [C# 教程首页](https://www.runoob.com/csharp/csharp-tutorial.html)（可搜索 JSON） |

> 💡 想系统了解 C# 的面向对象设计，可参考菜鸟教程的 [C# 面向对象](https://www.runoob.com/csharp/csharp-encapsulation.html) 系列。

---

## 七、实战：添加一个完整功能

假设我们要添加一个 `/spawn` 命令，把玩家传送到出生点。

### 步骤 1：创建命令类

新建 `Commands/SpawnCommand.cs`：

```csharp
using TShockAPI;

namespace MyFirstPlugin;

public class SpawnCommand : PluginCommand
{
    public override string[] Aliases { get; } = new[] { "spawn" };
    public override string Permission { get; } = "myfirstplugin.spawn";
    public override string HelpText { get; } = "Teleports you to spawn.";

    public override void Execute(CommandArgs args)
    {
        var player = args.Player;
        // 传送到世界出生点
        player.Teleport(Terraria.Main.spawnTileX * 16, Terraria.Main.spawnTileY * 16);
        player.SendSuccessMessage("已传送到出生点！");
    }
}
```

### 步骤 2：在管理器中注册

修改 `CommandManager.cs` 的命令列表：

```csharp
private static readonly List<PluginCommand> Commands = new()
{
    new HelloCommand(),
    new SpawnCommand(),   // ← 新增这一行
};
```

### 步骤 3：构建并测试

```powershell
dotnet build -c Release
```

把生成的 dll 放进 `ServerPlugins`，重启服务端后，输入 `/spawn` 即可。

### 步骤 4：授予权限（可选）

若要限制使用，在服务端控制台执行：

```
group addperm default myfirstplugin.spawn
```

> 小结：**新增命令 = 新建一个类 + 在列表里加一行**。这就是基类 + 管理器设计的威力。

### 同理：添加一个事件组

1. 新建继承 `PluginEvent` 的类，在 `Enable` 订阅、`Disable` 取消订阅；
2. 在 `EventManager.cs` 的 `Events` 列表里加一行。

---

## 八、C# 语法要点速查

以下是本项目中反复出现的 C# 特性，掌握它们足以读懂全部代码。
每个知识点都附有 **菜鸟教程对应章节链接**，点击即可深入学习。

### 8.1 命名空间与 using

```csharp
using TShockAPI;          // 引入命名空间，才能用其中的类型
namespace MyFirstPlugin;   // 文件级别的命名空间声明（C# 10+ 写法）
```

📖 菜鸟教程：[C# 命名空间](https://www.runoob.com/csharp/csharp-namespace.html)

### 8.2 类、继承与重写

```csharp
public class HelloCommand : PluginCommand  // 继承 PluginCommand
{
    public override string HelpText { get; } = "..." ; // 重写父类成员
}
```

- `abstract`：抽象成员，只有声明没有实现，子类必须实现；
- `virtual`：可被子类重写（非必须）；
- `override`：重写父类的 virtual/abstract 成员。

📖 菜鸟教程：[C# 类](https://www.runoob.com/csharp/csharp-class.html) ·
[C# 继承](https://www.runoob.com/csharp/csharp-inheritance.html) ·
[C# 多态性](https://www.runoob.com/csharp/csharp-polymorphism.html) ·
[C# 抽象类](https://www.runoob.com/csharp/csharp-abstraction.html)

### 8.3 属性与表达式主体

```csharp
public string WelcomeMessage { get; set; } = "默认值";  // 自动属性
public override string Name => PluginName;              // 表达式主体（只读）
```

📖 菜鸟教程：[C# 属性](https://www.runoob.com/csharp/csharp-property.html) ·
[C# 运算符](https://www.runoob.com/csharp/csharp-operators.html)（`=>` Lambda）

### 8.4 字符串插值与格式化

```csharp
$"Hello, {player.Name}!"                     // 插值 $
string.Format("欢迎 {0}", name)              // 占位符格式化
```

📖 菜鸟教程：[C# 字符串](https://www.runoob.com/csharp/csharp-string.html)

### 8.5 null 安全

```csharp
if (registered is not null) { ... }   // 判断非 null（比 != null 更安全）
var x = obj?.Property;                // 若 obj 为 null 则返回 null
```

📖 菜鸟教程：[C# 可空类型](https://www.runoob.com/csharp/csharp-nullable.html)

### 8.6 集合与 LINQ

```csharp
var list = new List<string> { "a", "b" };        // 集合初始化
var found = list.Find(c => c == "a");            // 查找第一个匹配
var filtered = list.Where(c => c.Length > 0);    // 过滤
```

📖 菜鸟教程：[C# 集合](https://www.runoob.com/csharp/csharp-collection.html) ·
[C# 泛型](https://www.runoob.com/csharp/csharp-generic.html)

### 8.7 事件订阅

```csharp
SomeEvent += Handler;   // 订阅
SomeEvent -= Handler;   // 取消订阅（必须配对）
```

📖 菜鸟教程：[C# 事件](https://www.runoob.com/csharp/csharp-event.html) ·
[C# 委托](https://www.runoob.com/csharp/csharp-delegate.html)

### 8.8 异常处理

```csharp
try { /* 可能出错的代码 */ }
catch (Exception ex) { /* 处理异常，ex.Message 是错误信息 */ }
```

📖 菜鸟教程：[C# 异常处理](https://www.runoob.com/csharp/csharp-exception-handling.html)

### 8.9 文件读写与 JSON

```csharp
File.ReadAllText(ConfigPath);   // 读文件
File.WriteAllText(ConfigPath, json); // 写文件
```

📖 菜鸟教程：[C# 文件的输入与输出](https://www.runoob.com/csharp/csharp-file-io.html)

---

## 九、调试与日志

### 9.1 输出日志

```csharp
TShock.Log.ConsoleInfo("普通信息");     // 控制台信息（白色）
TShock.Log.ConsoleError("错误信息");     // 控制台错误（红色）
TShock.Log.Info("写入日志文件");         // 写入 logs 文件夹
```

### 9.2 给玩家的提示分级

```csharp
player.SendInfoMessage("信息");      // 蓝
player.SendSuccessMessage("成功");   // 绿
player.SendErrorMessage("错误");     // 红
```

### 9.3 附加调试（VS Code）

使用 `.vscode/launch.json` 中的 **Attach to TShock Server** 配置：

1. 启动 TShock 服务端并加载你的插件；
2. VS Code 中按 `F5` → 选择该配置；
3. 在代码行号左侧点击打断点，即可单步调试。

> 调试时建议构建 **Debug** 版本（含 `.pdb` 符号文件）。

---

## 十、常见错误与排查

| 现象 | 可能原因 | 解决 |
| --- | --- | --- |
| 插件不加载 | 版本不匹配 / dll 放错目录 | 确认 TShock 6.2.1 + .NET 9，dll 放入 `ServerPlugins` |
| 命令重复触发 | `Dispose` 未取消注册 | 在 `Dispose` 中调用 `DeregisterAll` |
| 事件触发多次 | `Enable`/`Disable` 不对称 | 确保 `+=` 与 `-=` 一一对应 |
| 找不到类型（红线） | 缺少 using / 包未还原 | `dotnet restore`，补充 `using` |
| 配置读取失败 | 文件为空或 JSON 格式错误 | 删除异常 config.json 后重启，会重建 |
| `dotnet` 命令无效 | 未装 .NET SDK | 安装 .NET 9 SDK 并重启终端 |
| 玩家提示不显示 | 选错发送方法 | 用 `SendInfoMessage` 等而非写 `Console` |

---

## 十一、学习路径建议

```mermaid
graph LR
    A[读 Core.cs 理解入口] --> B[读 HelloCommand 理解命令]
    B --> C[读 PlayerEvents 理解事件]
    C --> D[读 Config 理解配置]
    D --> E[动手加一个命令]
    E --> F[动手加一个事件]
    F --> G[查阅 TShock API 文档]
```

1. **先跑通**：构建本项目并成功加载插件；
2. **再模仿**：照抄 `HelloCommand` 写自己的命令；
3. **后扩展**：添加事件、配置项；
4. **终进阶**：查阅 TShock 官方 API 文档，实现复杂功能。

### 分阶段学习计划（结合菜鸟教程）

**阶段一：C# 基础（约 3~5 天）**

1. 读 [C# 教程首页](https://www.runoob.com/csharp/csharp-tutorial.html) 了解全貌；
2. 按顺序学习：[环境设置](https://www.runoob.com/csharp/csharp-environment-setup.html) → [程序结构](https://www.runoob.com/csharp/csharp-program-structure.html) → [基本语法](https://www.runoob.com/csharp/csharp-basic-syntax.html) → [数据类型](https://www.runoob.com/csharp/csharp-data-types.html) → [变量](https://www.runoob.com/csharp/csharp-variables.html)；
3. 用 [在线编译器](https://www.runoob.com/try/runcode.php?filename=HelloWorld&type=cs) 练习 `Hello World`。

**阶段二：面向对象（约 3~5 天）**

1. 学习 [C# 类](https://www.runoob.com/csharp/csharp-class.html) 与 [C# 对象](https://www.runoob.com/csharp/csharp-class.html)；
2. 学习 [继承](https://www.runoob.com/csharp/csharp-inheritance.html)、[多态](https://www.runoob.com/csharp/csharp-polymorphism.html)、[抽象类](https://www.runoob.com/csharp/csharp-abstraction.html)；
3. 学习 [属性](https://www.runoob.com/csharp/csharp-property.html)、[方法](https://www.runoob.com/csharp/csharp-methods.html)；
4. 对照本项目 `PluginCommand.cs` / `HelloCommand.cs` 理解「基类 + 子类」。

**阶段三：本项目核心（约 2~3 天）**

1. 学习 [委托](https://www.runoob.com/csharp/csharp-delegate.html) 与 [事件](https://www.runoob.com/csharp/csharp-event.html)；
2. 学习 [集合](https://www.runoob.com/csharp/csharp-collection.html) 与 [泛型](https://www.runoob.com/csharp/csharp-generic.html)；
3. 学习 [异常处理](https://www.runoob.com/csharp/csharp-exception-handling.html) 与 [文件 I/O](https://www.runoob.com/csharp/csharp-file-io.html)；
4. 对照本项目 `PlayerEvents.cs` / `Config.cs` 理解事件与配置。

**阶段四：动手实践（持续）**

1. 按 [第七节](#七实战添加一个完整功能) 添加自己的命令；
2. 添加自己的事件组；
3. 查阅 TShock 官方源码/文档，实现更复杂的功能。

### 相关文档

- [README.md](../README.md) — 项目总览
- [构建教程.md](构建教程.md) — 命令行 + VS Code 构建成 dll

---

## 十二、菜鸟教程 C# 学习路线（附录）

以下是菜鸟教程 C# 教程的**完整章节索引**，建议收藏，遇到问题随时查阅。

### 基础部分

| 章节 | 链接 |
| --- | --- |
| C# 教程首页 | <https://www.runoob.com/csharp/csharp-tutorial.html> |
| C# 环境设置 | <https://www.runoob.com/csharp/csharp-environment-setup.html> |
| C# 程序结构 | <https://www.runoob.com/csharp/csharp-program-structure.html> |
| C# 基本语法 | <https://www.runoob.com/csharp/csharp-basic-syntax.html> |
| C# 数据类型 | <https://www.runoob.com/csharp/csharp-data-types.html> |
| C# 变量 | <https://www.runoob.com/csharp/csharp-variables.html> |
| C# 常量 | <https://www.runoob.com/csharp/csharp-constants.html> |
| C# 运算符 | <https://www.runoob.com/csharp/csharp-operators.html> |
| C# 判断 | <https://www.runoob.com/csharp/csharp-if-else.html> |
| C# 循环 | <https://www.runoob.com/csharp/csharp-loops.html> |
| C# 封装 | <https://www.runoob.com/csharp/csharp-encapsulation.html> |
| C# 方法 | <https://www.runoob.com/csharp/csharp-methods.html> |
| C# 数组 | <https://www.runoob.com/csharp/csharp-array.html> |
| C# 字符串 | <https://www.runoob.com/csharp/csharp-string.html> |
| C# 结构体 | <https://www.runoob.com/csharp/csharp-struct.html> |
| C# 枚举 | <https://www.runoob.com/csharp/csharp-enum.html> |
| C# 类 | <https://www.runoob.com/csharp/csharp-class.html> |

### 面向对象与进阶

| 章节 | 链接 |
| --- | --- |
| C# 继承 | <https://www.runoob.com/csharp/csharp-inheritance.html> |
| C# 多态性 | <https://www.runoob.com/csharp/csharp-polymorphism.html> |
| C# 运算符重载 | <https://www.runoob.com/csharp/csharp-operator-overloading.html> |
| C# 接口 | <https://www.runoob.com/csharp/csharp-interface.html> |
| C# 命名空间 | <https://www.runoob.com/csharp/csharp-namespace.html> |
| C# 预处理器指令 | <https://www.runoob.com/csharp/csharp-preprocessor-directives.html> |
| C# 正则表达式 | <https://www.runoob.com/csharp/csharp-regular-expressions.html> |
| C# 异常处理 | <https://www.runoob.com/csharp/csharp-exception-handling.html> |
| C# 文件的输入与输出 | <https://www.runoob.com/csharp/csharp-file-io.html> |
| C# 特性（Attribute） | <https://www.runoob.com/csharp/csharp-attribute.html> |
| C# 反射 | <https://www.runoob.com/csharp/csharp-reflection.html> |
| C# 属性（Property） | <https://www.runoob.com/csharp/csharp-property.html> |
| C# 索引器 | <https://www.runoob.com/csharp/csharp-indexer.html> |
| C# 委托 | <https://www.runoob.com/csharp/csharp-delegate.html> |
| C# 事件 | <https://www.runoob.com/csharp/csharp-event.html> |
| C# 集合 | <https://www.runoob.com/csharp/csharp-collection.html> |
| C# 泛型 | <https://www.runoob.com/csharp/csharp-generic.html> |
| C# 匿名方法 | <https://www.runoob.com/csharp/csharp-anonymous-methods.html> |
| C# 不安全代码 | <https://www.runoob.com/csharp/csharp-unsafe-codes.html> |
| C# 多线程 | <https://www.runoob.com/csharp/csharp-multithreading.html> |

### 在线练习

| 资源 | 链接 |
| --- | --- |
| 在线 C# 编译器 | <https://www.runoob.com/try/runcode.php?filename=HelloWorld&type=cs> |
| C# 实例 | <https://www.runoob.com/csharp/csharp-examples.html> |

---

> 本教程随项目代码同步更新。若代码结构变化，请对应调整示例。
> 菜鸟教程链接仅供学习参考，若链接失效可在 [菜鸟教程首页](https://www.runoob.com/) 搜索对应章节。
