# MyFirstPlugin

[![build](https://github.com/akexin/MyFirstPlugin/actions/workflows/ci.yml/badge.svg)](https://github.com/akexin/MyFirstPlugin/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

一个 TShock 插件项目，面向 **TShock 6.2.1**（Terraria 1.4.5.x），基于 **.NET 9**。

## 环境要求

| 组件 | 版本 |
| --- | --- |
| .NET SDK | 9.0 |
| TShock | 6.2.1 |
| TSAPI | 6.2.1 |
| Terraria | 1.4.5.x |

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- 一个 TShock 6.2.1 服务端（`TShock.Server.exe` / `TerrariaServer.exe`）

## 构建

```powershell
dotnet build -c Release
```

生成的插件 DLL 位于：

```
bin\Release\net9.0\MyFirstPlugin.dll
```

> 📖 命令行与 VS Code 两种构建方式的详细步骤、常见问题排查，请参考 [docs/构建教程.md](docs/构建教程.md)。
> 📚 C# 插件开发的完整教程，请参考 [docs/CSharp插件开发教程.md](docs/CSharp插件开发教程.md)。

## 安装

将 `MyFirstPlugin.dll` 复制到服务端的 `ServerPlugins` 文件夹，然后启动服务端。
该插件不需要其他文件：TShock/Terraria 的程序集由服务端进程自身提供。

## 配置

首次运行时，插件会创建 `tshock/MyFirstPlugin/config.json`，内容如下：

```json
{
  "WelcomeMessage": "Welcome to the server, {0}!"
}
```

`{0}` 会被替换为玩家名称。在游戏内使用 `/reload`（需要 `tshock.cfg.reload` 权限）即可重新加载配置。
模板必须包含且仅包含合法的 `{0}` 占位符；若写成非法模板（如 `{1}`），插件只会输出错误日志并使用内置兜底欢迎语，不会中断登录流程。

## 目录结构

| 文件 | 用途 |
| --- | --- |
| `Core.cs` | 插件入口点（`TerrariaPlugin`）；注册命令与事件 |
| `Config.cs` | JSON 配置的加载与保存 |
| `CommandManager.cs` | 注册/移除插件的聊天命令 |
| `PluginCommand.cs` | 命令的基类型 `PluginCommand` |
| `Models/PluginEvent.cs` | 事件组的基类型 `PluginEvent` |
| `EventManager.cs` | 注册/移除事件处理器 |
| `Commands/HelloCommand.cs` | 示例 `/hello` 命令（权限 `myfirstplugin.hello`） |
| `Events/PlayerEvents.cs` | 示例：登录欢迎 + `/reload` 处理器 |

## 添加你自己的命令

1. 在 `Commands/` 目录中新增一个继承自 `PluginCommand` 的类，并重写 `Aliases`、`Permission`、`HelpText` 和 `Execute`。
2. 在 `CommandManager.Commands` 中注册它。

## 添加你自己的事件

1. 新增一个继承自 `PluginEvent` 的类，在 `Enable` 中订阅事件、在 `Disable` 中取消订阅。
2. 在 `EventManager.Events` 中注册它。

## 注意事项

- 不设置权限节点（`Permission = ""`）的命令任何人都可以使用；
  若要限制访问，请设置一个权限节点并用 `group addperm default myfirstplugin.hello`（或类似命令）授予权限。
- 请在 `Dispose` 中始终取消订阅事件，以确保重载/卸载干净可靠。
- 配置中的 `WelcomeMessage` 模板受 `{0}` 约束：写错占位符只会打印错误日志并回退为内置欢迎语，不会导致玩家登录失败。

## 文档索引（docs/）

| 文档 | 说明 |
| --- | --- |
| [docs/构建教程.md](docs/构建教程.md) | 命令行 + VS Code 两种构建方式、产物位置、部署与 FAQ |
| [docs/CSharp插件开发教程.md](docs/CSharp插件开发教程.md) | TShock 插件开发完整教程（含菜鸟教程学习路线） |
| [CHANGELOG.md](CHANGELOG.md) | 版本更新日志 |

## 持续集成与安全

- **CI**：`.github/workflows/ci.yml` 在 `windows-latest` + `dotnet 9.0.x` 上自动构建、上传产物，并在打 `v*` tag 时发布 Release。
- **依赖更新**：`.github/dependabot.yml` 每周检查 NuGet 与 GitHub Actions 更新。
- **漏洞拦截**：项目启用 `NuGetAudit`（含传递依赖），并把 `NU1901`–`NU1904` 升级为编译错误，CI 会在引入已知漏洞依赖时直接失败。

## 代码推送（Git）

仓库使用 **SSH** 方式推送（`git@github.com:akexin/MyFirstPlugin.git`）。
若 `git push` 提示 `Permission denied (publickey)`，通常是 **22 端口被网络拦截**——
可在 `~/.ssh/config` 中让 GitHub 改走 443 端口（GitHub 官方支持）：

```
Host github.com
    HostName ssh.github.com
    Port 443
    User git
    IdentityFile ~/.ssh/id_ed25519
```

> ⚠️ 该文件须保存为 **UTF-8 无 BOM**，否则 git 会报 `Bad configuration option`。
> 完整步骤（生成密钥、添加公钥、切换远程）见 [docs/构建教程.md](docs/构建教程.md) 的 FAQ Q10–Q11。

## 许可证

本项目采用 [MIT License](LICENSE)。

Copyright (c) 2026 akexin
