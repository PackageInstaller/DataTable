using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace DarkUnitWorld.DzBehaviorTree;

[TaskDescription("判定是否处于个体警戒状态")]
[TaskCategory("DzGameOnly")]
public class DzIsIndividualAlertStateCondition : DzBTConditionBase
{
	[Tooltip("判定是否处于警戒状态")]
	public SharedBool isInIndividualAlertState;

	private bool lastIsIn;

	public override TaskStatus OnUpdate()
	{
		bool flag = InAlertState();
		if (lastIsIn != flag)
		{
			lastIsIn = flag;
		}
		if (isInIndividualAlertState.Value != flag)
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
		return dzUnitBridge.IsIndividualAlertState();
	}

	public override void OnReset()
	{
	}
}
