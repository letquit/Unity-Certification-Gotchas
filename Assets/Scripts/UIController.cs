using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// UI 控制器：演示 Canvas 启用切换与 Input System 集成的最小可考单元。
/// 
/// 💡 类名 UIController 的语义边界：
///   "Controller" 暗示对 UI 生命周期的管理权，而非 UI 内容本身；
///   区别于 UIManager（全局单例）或 UIPanel（纯展示组件），职责限定为“显隐控制”；
///   认证考试中常以此命名区分“控制逻辑”与“渲染逻辑”的考查维度。
/// </summary>
public class UIController : MonoBehaviour
{
    /// <summary>
    /// Canvas 引用：UI 渲染管线的根节点控制句柄。
    /// 
    /// 💡 [SerializeField] private 的封装语义：
    ///   私有字段 + 序列化标记，确保 Inspector 可赋值但外部代码不可篡改；
    ///   区别于 public Canvas 的开放访问，防止运行时意外替换导致渲染层级错乱；
    ///   认证考试常将“public Canvas”设为干扰项，考查对封装与序列化协同的理解。
    ///   
    /// 💡 Canvas.enabled 的性能含义：
    ///   enabled = false 时，Canvas 及其子元素完全跳过重建（Rebuild）与绘制（Render）；
    ///   不同于 GameObject.SetActive(false)，Canvas.enabled 保留对象激活状态，
    ///   允许协程/Update 继续执行，仅禁用渲染管线参与——这是性能优化的关键区分点。
    /// </summary>
    [SerializeField]
    private Canvas canvas;

    /// <summary>
    /// 帧更新循环：输入检测与 Canvas 状态切换的执行容器。
    /// 
    /// 💡 Update 轮询 vs Input Action 的事件驱动权衡：
    ///   wasPressedThisFrame 是 Input System 提供的帧级查询 API，本质仍是轮询；
    ///   对于低频、全局快捷键（如 ESC），Update 轮询开销可接受且实现简单；
    ///   若改为高频操作或多键组合，应迁移至 Input Action-based 事件订阅以避免每帧检查；
    ///   认证考试常以此代码为基准，考查“何时应从 Update 迁移到事件驱动”的判断标准。
    ///   
    /// 💡 Keyboard.current 的空安全隐含前提：
    ///   Input System 在未初始化或无键盘设备时，Keyboard.current 可能为 null；
    ///   此处未做 null 检查，依赖 Unity 默认行为（返回 null-safe wrapper）；
    ///   但在某些平台（如纯触屏移动设备）或测试环境中，直接访问 .escapeKey 可能抛异常；
    ///   认证考试中“此代码在移动端崩溃”是经典陷阱选项，考查对 Input System 设备抽象层的理解。
    /// </summary>
    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // 💡 canvas != null 检查的双重必要性：
            //   1. 防止未赋值引用导致的 NullReferenceException；
            //   2. 避免在 Canvas 被销毁后仍尝试访问（如场景卸载期间）；
            //   认证考试常省略此检查作为错误示例，考查对 Unity 对象生命周期边界的敏感度。
            if (canvas != null)
            {
                // 💡 !canvas.enabled 的原子切换语义：
                //   布尔取反操作在单线程 Update 中是原子的，无竞态风险；
                //   但若多个脚本同时控制同一 Canvas.enabled，会出现状态覆盖；
                //   认证考试中“UI 闪烁”问题常源于此类隐式状态竞争，考查对控制权归属的认知。
                canvas.enabled = !canvas.enabled;
            }
        }
    }
}