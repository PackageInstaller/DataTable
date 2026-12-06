using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace DarkUnitWorld.DzBehaviorTree;

[TaskDescription("判定是否进入警戒状态")]
[TaskCategory("DzGameOnly")]
public class DzIsInAlertStateCondition : DzBTConditionBase
{
	[Tooltip("判定是否处于警戒状态")]
	public SharedBool isInAlertState;

	private bool lastIsIn;

	public override TaskStatus OnUpdate()
	{
		bool flag = InAlertState();
		if (lastIsIn != flag)
		{
			lastIsIn = flag;
		}
		if (isInAlertState.Value != flag)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	private bool InAlertState()
	{
		if (dzUnitBridge == null)
		{
			return false;
		}
		return dzUnitBridge.IsInAlertState();
	}

	public override void OnReset()
	{
	}
}
