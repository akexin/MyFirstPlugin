# 更新日志（Changelog）

本文件记录本项目的重要变更。
格式参考 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/)，
版本号遵循 [语义化版本](https://semver.org/lang/zh-CN/)。

## [未发布]

### 计划中
- 更多示例命令与事件组，丰富教程模板内容。

## [1.0.0] - 2026-12-06

首个正式版本。

### 新增
- 插件入口 `Core.cs`（基于 `TerrariaPlugin`），统一注册命令与事件。
- `PluginCommand` 命令基类 + `CommandManager` 命令管理器。
- `PluginEvent` 事件基类 + `EventManager` 事件管理器。
- 示例命令 `/hello`（权限节点 `myfirstplugin.hello`）。
- 示例事件：玩家登录欢迎 + `/reload` 重载配置。
- JSON 配置读写（`tshock/MyFirstPlugin/config.json`）。
- 文档：`README.md`、`docs/构建教程.md`、`docs/CSharp插件开发教程.md`。
- 工程化：CI（`.github/workflows/ci.yml`）、Dependabot（`.github/dependabot.yml`）、
  `.editorconfig`、`.gitattributes`、MIT `LICENSE`。

### 变更
- `Types.cs` 重命名为 `PluginCommand.cs`（单类型文件按类型名命名）。
- 教程文件移入 `docs/` 目录。

### 修复
- **配置健壮性**：新增 `Config.FormatWelcome`，模板非法（如 `{1}`）时只输出错误日志并回退内置欢迎语，
  不再把异常抛入 TShock 登录链路。
- **配置加载**：移除加载成功后的冗余回写，避免静默丢弃用户自定义字段。
- **配置保存**：改为临时文件原子替换，避免写入中途失败损坏配置。
- **事件处理**：登录欢迎与重载处理器均增加异常防护。
- **命令注册**：注册前校验别名非空、检测重复注册，避免命令重复触发。
- **版本来源**：`Core.Version` 改读程序集版本，消除与 `csproj` 的双来源漂移。
- **安全依赖**：显式覆盖易受攻击的传递依赖到已修复版本。
  - `System.Text.Json` 8.0.4 → **8.0.5**（CVE-2024-43485）
  - `SQLitePCLRaw.lib.e_sqlite3` 2.1.10 → **2.1.12**（CVE-2025-6965）

### 安全
- 启用 `NuGetAudit`（含传递依赖），并把 `NU1901`–`NU1904` 升级为编译错误，CI 直接拦截漏洞依赖。
- 启用代码分析器（`AnalysisLevel=latest-recommended`）与构建时风格强制（`EnforceCodeStyleInBuild`）。

[未发布]: https://github.com/akexin/MyFirstPlugin/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/akexin/MyFirstPlugin/releases/tag/v1.0.0
