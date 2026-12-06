using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace DarkUnitWorld.DzBehaviorTree;

[TaskCategory("DzGameOnly")]
[TaskDescription("判定是否进入掩体附近")]
public class DzIsNearCoverCondition : DzBTConditionBase
{
	[Tooltip("判定是否在掩体中")]
	public SharedBool InNearCover;

	private bool lastIsIn;

	public override TaskStatus OnUpdate()
	{
		bool flag = IsNearCover();
		if (lastIsIn != flag)
		{
			lastIsIn = flag;
		}
		if (InNearCover.Value != flag)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	private bool IsNearCover()
	{
		if (dzUnitBridge == null)
		{
			return false;
		}
		return dzUnitBridge.IsNearCover();
	}

	public override void OnReset()
	{
	}
}
