using System;
using Unity.Properties;
using UnityEngine;

/// <summary>
/// 角色属性结构体：Unity.Properties 系统的目标数据类型示例。
/// 
/// 💡 struct 值类型选择的教学意图：
///   Properties 系统对值类型（struct）有原生支持，无需装箱即可遍历；
///   若使用 class，PropertyBag 仍可工作，但 ref 传递语义不同；
///   认证考试常以 struct 为题干，考查对“ref TContainer”参数必要性的理解。
/// </summary>
public struct CharacterStats
{
    /// <summary>
    /// 生命值字段：Properties 系统自动发现的公开字段。
    /// 
    /// 💡 public 字段的自动注册机制：
    ///   Unity.Properties 在编译期通过源生成器（Source Generator）为 public 字段生成 Property 描述符；
    ///   无需 [CreateProperty] 特性，除非需自定义名称、排除序列化或添加元数据；
    ///   区别于传统反射的运行时扫描，此过程零 GC、AOT 安全。
    /// </summary>
    public int health;
    
    /// <summary>
    /// 速度字段：与 health 构成最小可遍历数据集。
    /// </summary>
    public float speed;
}

/// <summary>
/// 属性访问器：演示 PropertyVisitor 模式的自定义实现。
/// 
/// 💡 PropertyVisitor 的设计哲学：
///   采用访问者模式（Visitor Pattern）将“遍历逻辑”与“数据处理逻辑”解耦；
///   VisitProperty 被 Properties 系统对每个属性回调一次，容器与值均以 ref 传递；
///   此模式避免为每个字段创建委托或闭包，全程无堆分配；
///   认证考试常将 PropertyVisitor 与 LINQ/反射遍历对比，考查对零分配数据访问的理解。
/// </summary>
public class PrintVisitor : PropertyVisitor
{
    /// <summary>
    /// 属性访问回调：对每个被访问属性执行打印操作。
    /// 
    /// 💡 泛型参数 TContainer/TValue 的类型擦除规避：
    ///   系统在编译期为每种 (TContainer, TValue) 组合生成特化调用，避免运行时类型检查；
    ///   ref TContainer 允许修改原始容器（如 SetValue），ref TValue 允许就地修改值；
    ///   property.Name 返回编译期确定的字符串字面量，非运行时拼接，零分配。
    /// </summary>
    protected override void VisitProperty<TContainer, TValue>(Property<TContainer, TValue> property,
        ref TContainer container, ref TValue value)
    {
        Debug.Log($"{property.Name} = {value}");
    }
}

/// <summary>
/// 测验示例：Unity.Properties 核心 API 的集成演示。
/// </summary>
public class QuizExample : MonoBehaviour
{
    private void Start()
    {
        // 💡 被注释的传统反射代码的教学对照：
        //   obj.GetType().GetFields() 在 IL2CPP 下可能因代码裁剪而丢失字段信息；
        //   每次调用产生 FieldInfo[] 数组分配，且无法保证 AOT 兼容性；
        //   Properties 系统是 Unity 为解决此问题而设计的专用替代方案。
        // var fields = obj.GetType().GetFields();
        // foreach (var field in fields) Debug.Log(field.Name);

        // 💡 PropertyBag.GetPropertyBag<T>() 的编译期解析：
        //   返回预生成的 IPropertyBag<CharacterStats> 实例，类型为 GeneratedPropertyBag；
        //   该实例缓存所有 Property 描述符，GetProperties() 返回只读枚举器，无分配；
        //   认证考试中“GetPropertyBag 是否触发反射”是经典陷阱，答案为否——它是源生成器产物。
        var bag = PropertyBag.GetPropertyBag<CharacterStats>();
        foreach (var property in bag.GetProperties())
            Debug.Log(property.Name);
        
        var stats = new CharacterStats();
        stats.health = 100;
        stats.speed = 5f;
        
        // 💡 PrintVisitor 实例复用的潜在优化点：
        //   Visitor 本身是无状态或轻状态的，可缓存复用避免重复构造；
        //   此处为教学清晰每次新建，生产环境中应考虑对象池或静态实例。
        var visitor = new PrintVisitor();
        
        // 💡 被注释的 bag.Accept vs PropertyContainer.Accept 的区别：
        //   bag.Accept(visitor, ref stats) 是底层 API，要求手动获取 bag；
        //   PropertyContainer.Accept(visitor, ref stats) 是高层封装，内部自动解析 bag；
        //   两者功能等价，但 PropertyContainer 提供更一致的入口点，推荐优先使用；
        //   认证考试可能考察两者关系，理解封装层有助于 API 迁移。
        // bag.Accept(visitor, ref stats);
        PropertyContainer.Accept(visitor, ref stats);
        
        // 💡 PropertyContainer.SetValue 的字符串键查找机制：
        //   "health" 作为属性名，在编译期生成的 PropertyBag 中进行哈希查找；
        //   查找失败时抛出异常（非静默失败），确保键名正确性；
        //   此 API 用于编辑器工具、网络同步等需动态写入的场景，替代反射 SetValue；
        //   认证考试中“SetValue 是否支持私有字段”取决于 [CreateProperty] 配置，默认仅 public。
        PropertyContainer.SetValue(ref stats, "health", 200);
        Debug.Log(stats.health);
    }
}