using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace DarkUnitWorld.DzBehaviorTree;

[TaskCategory("DzGameOnly")]
public class DzCustomTimeWaitAction : DzBTActionBase
{
	[Tooltip("等待 时间")]
	public SharedFloat waitTime = 5f;

	[Tooltip("时间等待Tag")]
	public SharedString WaitTag = string.Empty;

	public override void OnStart()
	{
		dzUnitBridge?.SetTimeWaitCondition(WaitTag.Value, waitTime.Value);
	}
}
