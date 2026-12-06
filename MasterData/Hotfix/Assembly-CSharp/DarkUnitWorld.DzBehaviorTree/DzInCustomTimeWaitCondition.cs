using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace DarkUnitWorld.DzBehaviorTree;

[TaskCategory("DzGameOnly")]
public class DzInCustomTimeWaitCondition : DzBTConditionBase
{
	[Tooltip("waitTag不能为null")]
	public SharedString waitTimeTag;

	[Tooltip("判定是否处于时间等待中")]
	public SharedBool isInTimeWait;

	private bool lastIsIn;

	public override TaskStatus OnUpdate()
	{
		bool flag = InCdWait();
		if (lastIsIn != flag)
		{
			lastIsIn = flag;
		}
		if (isInTimeWait.Value != flag)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	private bool InCdWait()
	{
		if (dzUnitBridge == null)
		{
			return false;
		}
		return dzUnitBridge.HasInCustomWait(waitTimeTag.Value);
	}

	public override void OnReset()
	{
	}
}
