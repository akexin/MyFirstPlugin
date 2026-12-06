using TerrariaApi.Server; // 引入 Terraria 服务器 API，用于访问 TerrariaPlugin 类型
using TShockAPI; // 引入 TShock API，用于访问 TShock.Log 日志
using TShockAPI.Hooks; // 引入 TShock 钩子，用于访问 PlayerHooks 与 GeneralHooks

namespace MyFirstPlugin; // 声明当前文件所属的命名空间

public class PlayerEvents : PluginEvent // 定义玩家事件组，继承自 PluginEvent
{ // 类定义开始
    public override void Enable(TerrariaPlugin plugin) // 重写启用方法，订阅事件
    { // 方法体开始
        TShockAPI.Hooks.PlayerHooks.PlayerPostLogin += OnPlayerPostLogin; // 订阅玩家登录后事件
        GeneralHooks.ReloadEvent += OnReload; // 订阅配置重载事件
    } // 方法体结束

    public override void Disable(TerrariaPlugin plugin) // 重写禁用方法，取消订阅事件
    { // 方法体开始
        TShockAPI.Hooks.PlayerHooks.PlayerPostLogin -= OnPlayerPostLogin; // 取消订阅玩家登录后事件
        GeneralHooks.ReloadEvent -= OnReload; // 取消订阅配置重载事件
    } // 方法体结束

    private void OnPlayerPostLogin(PlayerPostLoginEventArgs e) // 玩家登录后事件的处理方法
    { // 方法体开始
        try // 尝试发送欢迎消息，避免异常干扰登录流程
        { // try 块开始
            e.Player.SendInfoMessage(Config.FormatWelcome(Config.Settings.WelcomeMessage, e.Player.Name)); // 使用安全格式化发送欢迎消息
        } // try 块结束
        catch (Exception ex) // 捕获发送过程中的异常
        { // catch 块开始
            TShock.Log.ConsoleError($"[{Core.PluginName}] OnPlayerPostLogin failed: {ex.Message}"); // 输出错误日志，不再把异常抛进 TShock 登录链路
        } // catch 块结束
    } // 方法体结束

    private void OnReload(ReloadEventArgs e) // 配置重载事件的处理方法
    { // 方法体开始
        try // 尝试重新加载配置并通知玩家
        { // try 块开始
            Config.Load(); // 重新加载配置
            e.Player.SendSuccessMessage($"[{Core.PluginName}] Config reloaded."); // 通知发起重载的玩家配置已重新加载
        } // try 块结束
        catch (Exception ex) // 捕获重载过程中的异常
        { // catch 块开始
            TShock.Log.ConsoleError($"[{Core.PluginName}] OnReload failed: {ex.Message}"); // 输出错误日志
        } // catch 块结束
    } // 方法体结束
} // 类定义结束
