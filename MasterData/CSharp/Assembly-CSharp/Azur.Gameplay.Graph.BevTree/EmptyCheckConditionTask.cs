using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Category("Common")]
[Name("测试用Condition", 0)]
[Description("空的，测试用的Condition检查")]
public class EmptyCheckConditionTask : BaseConditionTask
{
	public bool Value;

	protected override bool OnCondition()
	{
		return Value;
	}
}
