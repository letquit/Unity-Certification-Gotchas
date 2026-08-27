using UnityEngine;

/// <summary>
/// 测验示例2：聚合 SO 数据访问、Prefab 实例化与 AddComponent 开销的最小可考场景。
/// 
/// 💡 类名 QuizExample2 的编号语义：
///   "QuizExample" 前缀明确标识此为认证考试教学用例，非生产代码；
///   数字后缀 "2" 暗示存在系列题目，本题聚焦 SO + 组件动态添加的交叉考点；
///   命名刻意保持中性，避免语义干扰，使考生注意力集中于机制而非业务。
/// </summary>
public class QuizExample2 : MonoBehaviour
{
    /// <summary>
    /// ScriptableObject 数据引用：SO 序列化引用的典型声明。
    /// 
    /// 💡 public StatsData 的序列化与访问特性：
    ///   public 字段自动参与 Unity 序列化，Inspector 中可直接拖拽赋值；
    ///   运行时通过 statsData.health 访问的是反序列化后的内存副本，非原始资产；
    ///   若未在 Inspector 赋值，statsData 为 null，Start 中的 Debug.Log 将抛 NullReferenceException；
    ///   认证考试常以“未赋值 SO 引用”作为运行时崩溃陷阱选项，考查对序列化引用完整性的理解。
    /// </summary>
    public StatsData statsData;
    
    /// <summary>
    /// 敌人预制体引用：Prefab 实例化的标准注入点。
    /// 
    /// 💡 [SerializeField] private 的封装必要性：
    ///   私有字段防止外部脚本在运行时替换 prefab 引用，避免实例化出错误对象；
    ///   序列化标记确保 Inspector 可赋值，兼顾安全性与编辑器工作流；
    ///   区别于 public GameObject enemyPrefab 的开放访问，体现“只读注入”设计原则；
    ///   认证考试中“prefab 被意外修改导致生成异常”是常见干扰项，考查对引用保护的认知。
    /// </summary>
    [SerializeField]
    private GameObject enemyPrefab;

    /// <summary>
    /// 初始化入口：SO 数据读取与 Prefab 实例化的执行容器。
    /// 
    /// 💡 Start 中访问 statsData 的时序安全性：
    ///   Start 在 Awake 之后、首帧 Update 之前执行，此时所有序列化引用已完成反序列化；
    ///   若在 Awake 中访问 statsData，可能因脚本执行顺序不确定而读到未初始化值；
    ///   认证考试常设置“Awake 中读取 SO 数据为默认值”为陷阱，考查对初始化时序的掌握。
    ///   
    /// 💡 Instantiate(enemyPrefab) 的隐式行为：
    ///   返回新实例的 GameObject 引用，但此处未接收返回值；
    ///   若后续需操作该实例（如设置父级、修改组件），必须缓存返回值；
    ///   认证考试中“Instantiate 后无法找到生成对象”是经典错误，考查对 API 返回值的敏感度。
    /// </summary>
    private void Start()
    {
        // 💡 字符串插值访问 SO 字段的零分配假象：
        //   $"Health: {statsData.health}..." 在 Debug.Log 中会触发 ToString 装箱与字符串拼接；
        //   虽非性能热点，但在高频调用路径中应避免；
        //   此处仅用于验证 SO 数据正确加载，非性能敏感代码。
        Debug.Log($"Health: {statsData.health}, Attack: {statsData.attack}");
        
        // 💡 被注释的 AddComponent<Rigidbody>() 的教学意图：
        //   AddComponent 在运行时触发组件构造、Awake/OnEnable 调用及内部注册开销；
        //   相比 Prefab 预置组件，动态添加产生额外 GC 分配与 CPU 峰值；
        //   认证考试常以“为何不直接在 Prefab 上挂 Rigidbody”为题干，考查对运行时开销的认知；
        //   注释保留此行，作为“可见的性能决策点”供考生辨析。
        // gameObject.AddComponent<Rigidbody>();
        
        Instantiate(enemyPrefab);
    }
}