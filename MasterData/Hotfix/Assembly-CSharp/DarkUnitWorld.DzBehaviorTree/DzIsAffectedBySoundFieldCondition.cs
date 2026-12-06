using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace DarkUnitWorld.DzBehaviorTree;

[TaskDescription("判定是否受到声场影响")]
[TaskCategory("DzGameOnly")]
public class DzIsAffectedBySoundFieldCondition : DzBTConditionBase
{
	[Tooltip("判定是否受到声场影响")]
	public SharedBool isAffectedBySoundField;

	private bool lastIsIn;

	public override TaskStatus OnUpdate()
	{
		bool flag = IsAffectedBySoundField();
		if (lastIsIn != flag)
		{
			lastIsIn = flag;
		}
		if (isAffectedBySoundField.Value != flag)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	private bool IsAffectedBySoundField()
	{
		if (dzUnitBridge == null)
		{
			return false;
		}
		return dzUnitBridge.IsAffectedBySoundField();
	}

	public override void OnReset()
	{
	}
}
