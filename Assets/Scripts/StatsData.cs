using UnityEngine;

/// <summary>
/// 代表一个角色或实体的基础统计数据资产。
/// 此 ScriptableObject 可在项目中创建多个实例，用于配置不同的统计数值。
/// </summary>
/// <remarks>
/// <b>自动图标约定（与 Gizmos 文件夹配合）：</b><br/>
/// 若要在项目窗口中为此类资产显示自定义图标，请将图片命名为 <c>类名 + " Icon.png"</c>，<br/>
/// 例如当前类名为 <c>StatsData</c>，则图片名为 <c>StatsData Icon.png</c>。<br/>
/// 存放路径规则：
/// <list type="bullet">
/// <item><description>无命名空间时：直接放在 <c>Assets/Gizmos/</c> 根目录。</description></item>
/// <item><description>有命名空间时：需放在 <c>Assets/Gizmos/</c> 下与命名空间路径一致的子目录中（例如命名空间 <c>Game.Data</c> 对应 <c>Gizmos/Game/Data/</c>）。</description></item>
/// </list>
/// </remarks>
[CreateAssetMenu(menuName = "Example/Stats Data")]
public class StatsData : ScriptableObject
{
    /// <summary>
    /// 生命值（HP）。
    /// </summary>
    public int health;

    /// <summary>
    /// 攻击力（Attack Power）。
    /// </summary>
    public int attack;
}