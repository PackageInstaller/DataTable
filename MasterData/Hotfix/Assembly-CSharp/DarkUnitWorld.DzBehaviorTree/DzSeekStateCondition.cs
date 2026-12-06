using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace DarkUnitWorld.DzBehaviorTree;

[TaskCategory("DzGameOnly")]
[TaskDescription("判定是否进入索敌状态")]
public class DzSeekStateCondition : DzBTConditionBase
{
	[Tooltip("判定是否进入索敌状态")]
	public SharedBool isInSeekState;

	private bool lastIsIn;

	public override TaskStatus OnUpdate()
	{
		bool flag = IsInSeekState();
		if (lastIsIn != flag)
		{
			lastIsIn = flag;
		}
		if (isInSeekState.Value != flag)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	private bool IsInSeekState()
	{
		if (dzUnitBridge == null)
		{
			return false;
		}
		return dzUnitBridge.IsInSeekState();
	}

	public override void OnReset()
	{
	}
}
